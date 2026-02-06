using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using Mediator.Ex.Chakad.HeaderCalculator.Shares;
using Mediator.Ex.Chakad.HeaderCalculator.Helpers;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-3213
namespace Mediator.Ex.Chakad.HeaderCalculator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var payload = CalculateHeaderReq(dispatcherMessage,logger);
                dispatcherMessage.SetExtraValue(HeaderCalculatorConst.SignHeaderPayload, payload);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PrivateMethods

        private static string CalculateHeaderReq(DispatcherMessage dispatcherMessage, ILogger logger)
        {
            var callerTerminalName = dispatcherMessage.RequestHeaders.GetValue(HeaderCalculatorConst.CallerTerminalName)?.FirstOrDefault()?.ToLower();

            var callerBranchCode = dispatcherMessage.RequestHeaders.GetValue(HeaderCalculatorConst.CallerBranchCode)?.FirstOrDefault();

            var callerBranchUserName = dispatcherMessage.RequestHeaders.GetValue(HeaderCalculatorConst.CallerBranchUserName)?.FirstOrDefault() ?? string.Empty;

            var apiVersion = dispatcherMessage.RequestHeaders.GetValue(HeaderCalculatorConst.ApiVersion)?.FirstOrDefault() ?? string.Empty;

            var trackId = dispatcherMessage.RequestHeaders.GetValue(HeaderCalculatorConst.TrackId)?.FirstOrDefault() ?? string.Empty;


            var bankId = dispatcherMessage.ApiOptions[HeaderCalculatorConst.BankId];
            bankId = bankId[^2..];

            #region ValidateRequestHeader

            var errorList = new List<ErrorItem>();
            if (!int.TryParse(dispatcherMessage.RequestHeaders.GetValue(HeaderCalculatorConst.CustomerAuthStatus)?.FirstOrDefault(), out var customerAuthStatus) || !new[] { 0, 1, 2, 3, 4 }.Contains(customerAuthStatus))
                ErrorHelper.GenerateErrorList(
                    errorList,
                    (int)RsCodeType.InvalidValue
                    , HeaderCalculatorConst.RequestHeader
                    , HeaderCalculatorConst.CustomerAuthStatus
                    );

            if (callerTerminalName == HeaderCalculatorConst.Branch)
            {
                if (string.IsNullOrWhiteSpace(callerBranchUserName))
                    ErrorHelper.GenerateErrorList(
                        errorList,
                        (int)RsCodeType.EmptyField,
                        HeaderCalculatorConst.RequestHeader,
                     HeaderCalculatorConst.CallerBranchUserName);
                else if (!string.IsNullOrWhiteSpace(callerBranchUserName) && callerBranchUserName.Length > 30)
                    ErrorHelper.GenerateErrorList(
                    errorList,
                        (int)RsCodeType.InvalidBase64Length,
                        HeaderCalculatorConst.RequestHeader,
                        HeaderCalculatorConst.CallerBranchUserName);

                if (string.IsNullOrWhiteSpace(callerBranchCode))
                    ErrorHelper.GenerateErrorList(
                        errorList,
                        (int)RsCodeType.EmptyField,
                        HeaderCalculatorConst.RequestHeader,
                        HeaderCalculatorConst.CallerBranchCode);
                else if (!string.IsNullOrWhiteSpace(callerBranchCode) && callerBranchCode.Length < 7)
                {
                    var length = (bankId + callerBranchCode).Length;
                    callerBranchCode = length < 7 ? bankId + callerBranchCode.PadLeft(7 - length + callerBranchCode.Length, '0') : bankId + callerBranchCode;
                    dispatcherMessage.RequestHeaders[HeaderCalculatorConst.CallerBranchCode] = new[] { callerBranchCode };
                }
                callerTerminalName = HeaderCalculatorConst.Branch.ToUpper();
            }
            else
            {
                if (string.IsNullOrWhiteSpace(callerBranchCode))
                {
                    if (dispatcherMessage.ApiOptions.TryGetValue(HeaderCalculatorConst.CallerBranchCodeConfig, out var branchCode) && !string.IsNullOrWhiteSpace(branchCode) && branchCode.Length < 7)
                    {
                        var length = (bankId + branchCode).Length;
                        callerBranchCode = length < 7 ? bankId + branchCode.PadLeft(7 - length + branchCode.Length, '0') : bankId + branchCode;
                    }
                    else
                    {
                        if (string.IsNullOrWhiteSpace(branchCode))
                        {
                            logger.LogWarning($"The given key '{HeaderCalculatorConst.CallerBranchCodeConfig}' was not present in the dictionary");
                            ErrorHelper.GenerateErrorList(
                            errorList,
                            (int)RsCodeType.UnknownError, string.Empty, string.Empty);
                        }
                        else
                            callerBranchCode = branchCode;
                    }

                    if (!dispatcherMessage.RequestHeaders.ContainsKey(HeaderCalculatorConst.CallerBranchCode))
                        dispatcherMessage.RequestHeaders.Add(HeaderCalculatorConst.CallerBranchCode, new[] { callerBranchCode });
                    else
                        dispatcherMessage.RequestHeaders[HeaderCalculatorConst.CallerBranchCode] = new[] { callerBranchCode };
                }
                else
                {
                    if (callerBranchCode.Length < 7)
                    {
                        var length = (bankId + callerBranchCode).Length;
                        callerBranchCode = length < 7 ? bankId + callerBranchCode.PadLeft(7 - length + callerBranchCode.Length, '0') : bankId + callerBranchCode;
                        dispatcherMessage.RequestHeaders[HeaderCalculatorConst.CallerBranchCode] = new[] { callerBranchCode };
                    }
                }

                if (!string.IsNullOrWhiteSpace(callerTerminalName))
                {
                    var terminals = dispatcherMessage.ApiOptions[HeaderCalculatorConst.ChakadTerminalName].ToLower().SplitString(",");

                    if (!terminals.Any(x => x.Equals(callerTerminalName, StringComparison.OrdinalIgnoreCase)) && !callerTerminalName.Contains("|"))
                        ErrorHelper.GenerateErrorList(
                            errorList,
                            (int)RsCodeType.InvalidValue,
                            HeaderCalculatorConst.RequestHeader,
                            HeaderCalculatorConst.CallerTerminalName);

                    if (callerTerminalName.Length > 30)
                        ErrorHelper.GenerateErrorList(
                            errorList,
                            (int)RsCodeType.CallerTerminalNameMustLessThan30Characters,
                            HeaderCalculatorConst.RequestHeader,
                            HeaderCalculatorConst.CallerTerminalName);
                }
                else
                    ErrorHelper.GenerateErrorList(
                        errorList,
                        (int)RsCodeType.CallerTerminalNameEmpty,
                        HeaderCalculatorConst.RequestHeader,
                        HeaderCalculatorConst.CallerTerminalName);
            }

            if (!string.IsNullOrWhiteSpace(callerBranchCode) && !long.TryParse(callerBranchCode, out _))
                ErrorHelper.GenerateErrorList(
                    errorList,
                    (int)RsCodeType.InvalidValue,
                    HeaderCalculatorConst.RequestHeader,
                 HeaderCalculatorConst.CallerBranchCode);

            if (!string.IsNullOrWhiteSpace(callerBranchCode) && !new[] { 7, 10 }.Contains(callerBranchCode.Length))
                ErrorHelper.GenerateErrorList(
                      errorList,
                      (int)RsCodeType.InvalidBase64Length,
                      HeaderCalculatorConst.RequestHeader,
                      HeaderCalculatorConst.CallerBranchCode);

            if (errorList.Any())
                throw new MediatorException("RequestHeaderNotValid", (int)RsCodeType.WrongInputParameters, errorList);

            #endregion

            dispatcherMessage.RequestHeaders[HeaderCalculatorConst.CallerTerminalName] = new[] { callerTerminalName };

            return apiVersion + customerAuthStatus + callerTerminalName + callerBranchCode + callerBranchUserName;
        }

        #endregion
    }
}