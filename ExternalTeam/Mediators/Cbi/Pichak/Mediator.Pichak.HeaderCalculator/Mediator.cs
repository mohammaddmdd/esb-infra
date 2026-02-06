using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Pichak.HeaderCalculator.Shared;
using Mediator.Pichak.HeaderCalculator.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;

//ESBEX-3527
namespace Mediator.Pichak.HeaderCalculator
{
    public class Mediator : ISingleFlowMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var payload = CalculateHeaderReq(dispatcherMessage);
                dispatcherMessage.SetExtraValue(HeaderCalculatorConst.SignHeaderPayload, payload);
                dispatcherMessage.IsPreMediationStep = true;
            }
            catch (MediatorException ex)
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

        private static string CalculateHeaderReq(DispatcherMessage dispatcherMessage)
        {
            var callerTerminalName = dispatcherMessage.RequestHeaders.GetValue(HeaderCalculatorConst.CallerTerminalName)?.FirstOrDefault()?.ToLower();

            var callerBranchCode = dispatcherMessage.RequestHeaders.GetValue(HeaderCalculatorConst.CallerBranchCode)?.FirstOrDefault();

            var callerBranchUserName = dispatcherMessage.RequestHeaders.GetValue(HeaderCalculatorConst.CallerBranchUserName)?.FirstOrDefault() ?? string.Empty;

            var apiVersion = dispatcherMessage.RequestHeaders.GetValue(HeaderCalculatorConst.ApiVersion)?.FirstOrDefault() ?? string.Empty;

            var trackId = dispatcherMessage.RequestHeaders.GetValue(HeaderCalculatorConst.TrackId)?.FirstOrDefault() ?? string.Empty;

            #region ValidateRequestHeader

            var errorList = new List<ErrorItem>();

            if (!int.TryParse(dispatcherMessage.RequestHeaders.GetValue(HeaderCalculatorConst.CustomerAuthStatus)?.FirstOrDefault(), out var customerAuthStatus) || !new[] { 0, 1, 2, 3, 4 }.Contains(customerAuthStatus))
                ErrorHelper.GenerateErrorList(
                    errorList,
                    (int)RsCodeType.InvalidValue
                    , HeaderCalculatorConst.RequestHeader
                    , HeaderCalculatorConst.CustomerAuthStatus
                    );

            if (string.IsNullOrWhiteSpace(callerBranchCode))
            {
                if (dispatcherMessage.ApiOptions.TryGetValue(HeaderCalculatorConst.CallerBranchCodeConfig, out var branchCode) &&
                    !string.IsNullOrWhiteSpace(branchCode) && branchCode.Length < 7)
                    callerBranchCode = branchCode.PadLeft(7, '0');
                else
                    callerBranchCode = branchCode;

                if (string.IsNullOrEmpty(callerBranchCode) && !(dispatcherMessage.StaticValues.TryGetValue("SendEmptyBranchCodeAllowed", out var skipFillBranchCode) &&
                                                                !string.IsNullOrWhiteSpace(skipFillBranchCode) &&
                                                                skipFillBranchCode.ToSafeBool()
                                                               )
                   )
                {
                    ErrorHelper.GenerateErrorList(
                        errorList,
                        (int)RsCodeType.EmptyField,
                        HeaderCalculatorConst.RequestHeader,
                        HeaderCalculatorConst.CallerBranchCode);
                }
                else
                {
                    if (!dispatcherMessage.RequestHeaders.ContainsKey(HeaderCalculatorConst.CallerBranchCode))
                        dispatcherMessage.RequestHeaders.Add(HeaderCalculatorConst.CallerBranchCode, new[] { callerBranchCode });
                    else
                        dispatcherMessage.RequestHeaders[HeaderCalculatorConst.CallerBranchCode] = new[] { callerBranchCode };
                }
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

            if (callerTerminalName == HeaderCalculatorConst.Branch)
            {
                if (string.IsNullOrEmpty(callerBranchUserName))
                    ErrorHelper.GenerateErrorList(
                        errorList,
                        (int)RsCodeType.EmptyField,
                        HeaderCalculatorConst.RequestHeader,
                     HeaderCalculatorConst.CallerBranchUserName);

                else if (!string.IsNullOrEmpty(callerBranchUserName) && callerBranchUserName.Length > 30)
                    ErrorHelper.GenerateErrorList(
                    errorList,
                        (int)RsCodeType.InvalidBase64Length,
                        HeaderCalculatorConst.RequestHeader,
                        HeaderCalculatorConst.CallerBranchUserName);

                callerTerminalName = HeaderCalculatorConst.Branch.ToUpper();
            }
            else
            {
                if (!string.IsNullOrEmpty(callerTerminalName))
                {
                    var terminals = dispatcherMessage.ApiOptions[HeaderCalculatorConst.PichakTerminalName].ToLower().SplitString(",");

                    if (!terminals.Any(x => x.Equals(callerTerminalName, StringComparison.OrdinalIgnoreCase)) && !callerTerminalName.Contains("|"))
                        ErrorHelper.GenerateErrorList(
                            errorList,
                            (int)RsCodeType.InvalidValue,
                            HeaderCalculatorConst.RequestHeader,
                            HeaderCalculatorConst.CallerTerminalName);

                    if (callerTerminalName.Length > 30)
                        ErrorHelper.GenerateErrorList(
                            errorList,
                            (int)RsCodeType.InvalidValue,
                            HeaderCalculatorConst.RequestHeader,
                            HeaderCalculatorConst.CallerTerminalName);
                }

                else
                {
                    ErrorHelper.GenerateErrorList(
                        errorList,
                        (int)RsCodeType.InvalidValue,
                        HeaderCalculatorConst.RequestHeader,
                        HeaderCalculatorConst.CallerTerminalName);
                }
            }

            if (errorList.Any())
                throw new MediatorException("RequestHeaderNotValid", (int)RsCodeType.WrongInputParameters, errorList);

            #endregion

            dispatcherMessage.RequestHeaders[HeaderCalculatorConst.CallerTerminalName] = new[] { callerTerminalName };

            return apiVersion + customerAuthStatus + callerTerminalName + callerBranchCode + callerBranchUserName;
        }

        #endregion

    }
}