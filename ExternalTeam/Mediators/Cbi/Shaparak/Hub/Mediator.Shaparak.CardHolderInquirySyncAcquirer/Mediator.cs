using System;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Shaparak.CardHolderInquirySyncAcquirer.Models;
using Mediator.Shaparak.CardHolderInquirySyncAcquirer.Shared;
using Mediator.Shaparak.CardHolderInquirySyncAcquirer.Helpers;

namespace Mediator.Shaparak.CardHolderInquirySyncAcquirer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();

                inputRequest.Validate();

                var getTranasction = await dispatcherMessage.GetTransactionId(inputRequest.TransactionId);
                if (!getTranasction.IsSuccess)
                    throw new MediatorException("CheckInputTrxIdOrBTM", getTranasction.RsCode);

                var privateKey = CommonHelper.GetValStaticOrApiOption(dispatcherMessage, HubConst.ESBPrivateKey);
                GenerateTransaction(dispatcherMessage, logger, inputRequest, getTranasction, privateKey);

                if (!dispatcherMessage.StaticValues.TryGetValue(dispatcherMessage.ClientId.ToSafeString(), out var authorization) || string.IsNullOrWhiteSpace(authorization))
                {
                    var shaparakUsername = dispatcherMessage.ApiOptions[HubConst.ShaparakUsername];
                    var shaparakPassword = dispatcherMessage.ApiOptions[HubConst.ShaparakPassword];
                    authorization = $"{shaparakUsername}:{shaparakPassword}";
                }

                CalculateHeaders(dispatcherMessage, authorization);

                var terminalTypes = dispatcherMessage.ApiOptions[HubConst.TerminalTypes].SplitString(",").Select(s => s.SplitString(":")).ToDictionary(key => key.FirstOrDefault(), value => value.LastOrDefault());

                var mappedTerminalType = terminalTypes.SingleOrDefault(x => x.Key.ToSafeInt() == (int)inputRequest.TerminalType.GetValueOrDefault()).Value;
                var shaparakTerminalType = (ShaparakTerminalType)mappedTerminalType.ToSafeInt();

                var outputRequest = OutputRequest.Set(inputRequest, shaparakTerminalType);

                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = HubConst.JsonContentType;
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
                var response = dispatcherMessage.EndPointResponse?.JsonDeserialize<Response>();
                if (response == null)
                    throw new MediatorException("ShaparakResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                List<ErrorItemWithValue> errors = null;
                if ((response.Status != "0" && response.Status != "1") || string.IsNullOrEmpty(response.ApprovalCode))
                {
                    if (response.Status == "3")
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.TransactionNotFound);
                    else
                        (message, errors) = await GenerateErrors(requestManager, response);
                }
                else if (response.Status == "1")
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                else
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InProcess);

                UpdateTransaction(dispatcherMessage, message, response);

                var result = Result.Set(message, response.Status == "1" ? response : null, errors);
                dispatcherMessage.EndPointResponse = result.ToSafeJson();
                dispatcherMessage.ContentType = HubConst.JsonContentType;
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

        #region Private Methods  

        private static void GenerateTransaction(DispatcherMessage dispatcherMessage, ILogger logger, InputRequest inputRequest, GetTranasctionModel getTranasction, string privateKey)
        {

            var transactionObj = new TransferCardTransaction
            {
                TransactionId = getTranasction.TransactionId,
                MerchantId = inputRequest.AcceptorCode,
                Amount = inputRequest.Amount,
                EncryptDestinationPAN = CommonHelper.EncryptData(inputRequest.DestinationPAN, privateKey, logger),
                HashDestinationPAN = CommonHelper.HashSha256(inputRequest.DestinationPAN, logger),
                MaskDestinationPAN = CommonHelper.MaskData(inputRequest.DestinationPAN),
                TermId = inputRequest.TerminalNumber,
                TerminalType = inputRequest.TerminalType.ToSafeString(),
                ClientIp = inputRequest.SourceAddress,
                SpecialNumber = inputRequest.SpecialNumber,
                IsShaparak = true,
                RegistrationDate = dispatcherMessage.RequestResponse.RequestDateTime,
                CardId = inputRequest.CardId
            };

            var transaction = new Transaction<TransferCardTransaction>(getTranasction.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.CardInformation);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private static void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response)
        {
            var lastTran = dispatcherMessage.Transactions.Last();
            var tranObj = (TransferCardTransaction)lastTran.TransactionObject;

            lastTran.RsCode = message.RsCode;
            tranObj.IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult;
            tranObj.ApprovalCode = response.ApprovalCode;
            tranObj.CardHolderName = response.CardHolderName;
            tranObj.AdditionalResponseData = response.AdditionalResponseData;
            tranObj.SeqNumber = response.Stan.ToSafeInt();
            tranObj.RegistrationDate = response.RegistrationDate.GetLocalTimeFromUtcByMilliSec();
            tranObj.TransactionDate = response.TransactionDate.GetLocalTimeFromUtcByMilliSec();
            tranObj.ReferenceNumber = response.Rrn;
            tranObj.Error = response.Errors.ToSafeJson();
            tranObj.SecurityFactor = response.SecurityFactor;
        }

        private static void CalculateHeaders(DispatcherMessage dispatcherMessage, string auth)
        {
            var authorization = $"{HubConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
            var headersDictionary = new Dictionary<string, string>()
            {
                { HubConst.Authorization, authorization }
            };

            HeadersHelper.AddHeaders(dispatcherMessage, headersDictionary);
        }

        private async Task<(Message rootMessage, List<ErrorItemWithValue> errors)> GenerateErrors(IRequestManager requestManager, Response response)
        {
            var rootMessage = await requestManager.GetResultMessageByRsCode((int)RsCodeType.FailedResponseFromServiceProvider);
            if (response.Errors == null || !response.Errors.Any())
            {
                return (rootMessage, null);
            }

            Message message;
            var errorResponseList = new List<ErrorItemWithValue>();
            var propertiesMapping = ExtractInputProperties();

            foreach (var error in response.Errors)
            {
                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(HubConst.SourceName, error.ErrorCode);

                if (message.RsCode == 4129 && !string.IsNullOrWhiteSpace(error.ErrorDescription))
                    message.FaMessage = error.ErrorDescription;

                if (!string.IsNullOrWhiteSpace(error.ReferenceName))
                {
                    var referenceNames = error.ReferenceName.SplitString(":");
                    foreach (var referenceName in referenceNames)
                    {
                        var propPath = propertiesMapping.FirstOrDefault(p => p.Key.IndexOf(referenceName, StringComparison.OrdinalIgnoreCase) >= 0).Value ?? referenceName;

                        var errorItem = new ErrorItemWithValue
                        {
                            Desc = message.FaMessage,
                            Code = message.RsCode,
                            ParamName = propPath,
                            ParamPath = propPath,
                            Values = new List<object> { error.OriginalValue }
                        };
                        errorResponseList.Add(errorItem);
                    }
                }
                else if (response.Errors.Count == 1)
                    return (message, null);
                else
                {
                    errorResponseList.Add(new ErrorItemWithValue
                    {
                        Code = message.RsCode,
                        Desc = message.FaMessage,
                        Values = new List<object> { error.OriginalValue }
                    });
                }
            }
            return (rootMessage, errorResponseList);
        }

        private Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
                     {
                        { "trackingNumber" , nameof(InputRequest.TransactionId) },
                        { "sourcePAN" , nameof(InputRequest.CardId) },
                        { "destinationPAN" , nameof(InputRequest.DestinationPAN) },
                        { "amount" , nameof(InputRequest.Amount) },
                        { "referenceNumber" , nameof(InputRequest.SpecialNumber) },
                        { "sourceAddress" , nameof(InputRequest.SourceAddress) },
                        { "localization" , nameof(InputRequest.Localization) },
                        { "acceptorCode" , nameof(InputRequest.AcceptorCode) },
                        { "terminalNumber" , nameof(InputRequest.TerminalNumber) },
                        { "terminalType" , nameof(InputRequest.TerminalType) },
                     };
        }

        #endregion
    }
}
