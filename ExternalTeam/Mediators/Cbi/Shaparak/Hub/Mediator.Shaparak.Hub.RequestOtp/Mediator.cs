using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using Mediator.Shaparak.Hub.RequestOtp.Models;
using Mediator.Shaparak.Hub.RequestOtp.Shares;
using Mediator.Shaparak.Hub.RequestOtp.Helpers;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using Mediator.Shaparak.Hub.RequestOtp.Shares.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using Mediator.Shaparak.Hub.RequestOtp.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using HeadersHelper = Mediator.Shaparak.Hub.RequestOtp.Helpers.HeadersHelper;

namespace Mediator.Shaparak.Hub.RequestOtp
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                var securityType = dispatcherMessage.ApiOptions[MediatorConst.SecurityType];
                var terminalTypes = dispatcherMessage.ApiOptions[MediatorConst.TerminalTypes].SplitString(",").ToList();
                var transactionTypes = dispatcherMessage.ApiOptions[MediatorConst.TransactionTypes].SplitString(",").ToList();

                inputRequest.Validate(terminalTypes, transactionTypes);
                var hasSourcePan = !string.IsNullOrWhiteSpace(inputRequest.SourcePAN);
                dispatcherMessage.SetExtraValue(MediatorConst.HasSourcePan, hasSourcePan);
                var sourcePan = hasSourcePan ? inputRequest.SourcePAN : inputRequest.CardId;

                var securityFactor = securityType == ((int)SecurityType.DigitalSign).ToString()
                    ? GenerateSecurityFactor(dispatcherMessage, inputRequest, sourcePan, logger)
                    : string.Empty;
                var outputRequest = OutputRequest.Create(inputRequest, sourcePan, securityFactor, securityType.ToSafeInt());
                GenerateHeader(dispatcherMessage);
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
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
        
        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (!dispatcherMessage.IsSuccessStatusCode)
                    throw new MediatorException("Service has Error", (int)RsCodeType.UnknownError);

                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.UnknownError);

                var rsCode = response.Status == (int)StatusType.Rejection ? (int)RsCodeType.UnknownError : (int)RsCodeType.SuccessResult;
                var message = await requestManager.GetResultMessageByRsCode(rsCode);

                var errors = await GenerateErrors(dispatcherMessage, requestManager, response.Errors);

                var result = Result.Create(message, response, errors);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, (int)RsCodeType.UnknownError);
            }
        }

        #region PRIVATE METHODS

        private string GenerateSecurityFactor(DispatcherMessage dispatcherMessage, InputRequest inputRequest, string sourcePan, ILogger logger)
        {
            if (inputRequest is null) return null;
            var rrn = !string.IsNullOrWhiteSpace(inputRequest.RefrenceNumber) ? inputRequest.RefrenceNumber : "null";
            var stan = inputRequest.SeqNumber != null ? inputRequest.SeqNumber.ToString() : "null";

            var dataToSign = $"{inputRequest.TrackingNumber}|{sourcePan}|{inputRequest.DestinationPAN}|{inputRequest.Amount}|{inputRequest.TransactionType}|{inputRequest.AcceptorCode}|{inputRequest.TerminalNumber}|{inputRequest.TerminalType}|{inputRequest.AccessAddress}|{rrn}|{stan}|";
            string signedData = SignData(dispatcherMessage, dataToSign, logger);
            return signedData;
        }

        private string SignData(DispatcherMessage dispatcherMessage, string dataToSign, ILogger logger)
        {
            try
            {                 
                if (!dispatcherMessage.StaticValues.TryGetValue($"{dispatcherMessage.ClientId.ToSafeString()}-PrivateKey", out var privateKey) || string.IsNullOrWhiteSpace(privateKey))
                {
                    privateKey = dispatcherMessage.ApiOptions[MediatorConst.PrivateKey];
                }

                var dataBytes = dataToSign.ConvertToBytes();
                
                var signData = SignHelper.SignSha256(dataToSign.ConvertToBytes(), privateKey, logger);
                if (signData == null)
                    throw new MediatorException("Invalid signedData", (int)RsCodeType.WrongInputParameters);

                return Convert.ToBase64String(signData);
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException("ErrorInSignData", (int)RsCodeType.UnknownError);
            }
        }

        private void GenerateHeader(DispatcherMessage dispatcherMessage)
        {
            if (!dispatcherMessage.StaticValues.TryGetValue(dispatcherMessage.ClientId.ToSafeString(), out var authorization) || string.IsNullOrWhiteSpace(authorization))
            {
                var username = dispatcherMessage.ApiOptions[MediatorConst.Username];
                var password = dispatcherMessage.ApiOptions[MediatorConst.Password];
                authorization = $"{username}:{password}";
            }
                        
            HeadersHelper.AddHeaders(dispatcherMessage, new Dictionary<string, string>()
                {
                    { MediatorConst.Authorization, $"{MediatorConst.Basic} {Convert.ToBase64String(authorization.ConvertToBytes())}" }
                }
            );
        }

        private async Task<List<ErrorItemWithValue>> GenerateErrors(DispatcherMessage dispatcherMessage, IRequestManager requestManager, Error[] errors)
        {
            if (errors == null || !errors.Any())
                return null;

            var errorList = new List<ErrorItemWithValue>();
            var properties = ExtractInputProperties(dispatcherMessage);
            foreach (var error in errors)
            {
                var mappedError = await requestManager.GetThirdPartyResultMessages(MediatorConst.SourceName, error.ErrorCode.ToString());
                var param = !string.IsNullOrWhiteSpace(error.ReferenceName)
                    ? properties.FirstOrDefault(p => p.Key.IndexOf(error.ReferenceName, StringComparison.OrdinalIgnoreCase) >= 0).Value
                    : null;
                var errorItem = new ErrorItemWithValue
                {
                    Code = mappedError.RsCode,
                    Desc = mappedError.FaMessage,
                    ParamName = param,
                    ParamPath = param,
                    Values = param == null ? null : new List<object> { error.OriginalValue }
                };
                errorList.Add(errorItem);
            }
            return errorList;
        }

        private Dictionary<string, string> ExtractInputProperties(DispatcherMessage dispatcherMessage)
        {
            var hasSourcePan = dispatcherMessage.GetExtraValue<bool>(MediatorConst.HasSourcePan);
            return new Dictionary<string, string>
                     {
                        { "acceptorCode" , nameof(InputRequest.AcceptorCode) },
                        { "acceptorName" , nameof(InputRequest.AcceptorName) },
                        { "terminalNumber" , nameof(InputRequest.TerminalNumber) },
                        { "terminalType" , nameof(InputRequest.TerminalType) },
                        { "accessAddress" , nameof(InputRequest.AccessAddress) },
                        { "amount" , nameof(InputRequest.Amount) },
                        { "approvalCode" , nameof(InputRequest.ApprovalCode) },
                        { "destinationPAN" , nameof(InputRequest.DestinationPAN) },
                        { "iin" , nameof(InputRequest.Iin) },
                        { "rrn" , nameof(InputRequest.RefrenceNumber) },
                        { "trackingNumber" , nameof(InputRequest.TrackingNumber) },
                        { "transactionType" , nameof(InputRequest.TransactionType) },
                        { "stan" , nameof(InputRequest.SeqNumber) },
                        { "sourcePAN" , hasSourcePan?nameof(InputRequest.SourcePAN):nameof(InputRequest.CardId) }
                     };
        }

        #endregion
    }
}
