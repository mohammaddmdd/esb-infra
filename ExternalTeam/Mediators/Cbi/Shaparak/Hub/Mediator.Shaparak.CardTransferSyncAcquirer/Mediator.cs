using System;
using System.Linq;
using System.Threading.Tasks;
using System.Collections.Generic;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using Mediator.Shaparak.CardTransferSyncAcquirer.Shares;
using Mediator.Shaparak.CardTransferSyncAcquirer.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.Shaparak.CardTransferSyncAcquirer.Helpers;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using Mediator.Shaparak.CardTransferSyncAcquirer.Shares.Enums;
using HeaderHelper = Mediator.Shaparak.CardTransferSyncAcquirer.Helpers.HeaderHelper;

namespace Mediator.Shaparak.CardTransferSyncAcquirer
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var inputRequest = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequest>();
                inputRequest.Validate();
                if (inputRequest.AutoVerify == null)
                {
                    var autoVerifyDefault = dispatcherMessage.ApiOptions[MediatorConst.AutoVerifyDefault];
                    inputRequest.AutoVerify = autoVerifyDefault.ToSafeBool();
                }

                if (!dispatcherMessage.StaticValues.TryGetValue(dispatcherMessage.ClientId.ToSafeString(), out var authorization) || string.IsNullOrWhiteSpace(authorization))
                {
                    var shaparakUsername = dispatcherMessage.ApiOptions[MediatorConst.Username];
                    var shaparakPassword = dispatcherMessage.ApiOptions[MediatorConst.Password];
                    authorization = $"{shaparakUsername}:{shaparakPassword}";
                }

                CalculateHeader(dispatcherMessage, authorization);

                var getTransactionId = await dispatcherMessage.GetTransactionId(inputRequest.TransactionId);
                if (!getTransactionId.IsSuccess)
                    throw new MediatorException("CheckInputTrxIdOrBTM", getTransactionId.RsCode);
                inputRequest.TransactionId = getTransactionId.RequestTransactionId;

                var terminalTypes = dispatcherMessage.ApiOptions[MediatorConst.TerminalTypes].SplitString(",").Select(s => s.SplitString(":")).ToDictionary(key => key.FirstOrDefault(), value => value.LastOrDefault());

                var mappedTerminalType = terminalTypes.SingleOrDefault(x => x.Key.ToSafeInt() == (int)inputRequest.TerminalType.GetValueOrDefault()).Value;
                var shaparakTerminalType = (ShaparakTerminalType)mappedTerminalType.ToSafeInt();

                var outputRequest = OutputRequest.Set(inputRequest, shaparakTerminalType);
                dispatcherMessage.ContentType = MediatorConst.JsonContentType;
                dispatcherMessage.SecondaryBodyBytes = outputRequest.ToSafeJson().ConvertToBytes();
                dispatcherMessage.SetExtraValue(MediatorConst.AutoVerify, inputRequest.AutoVerify);
                AddTransaction(dispatcherMessage, logger, inputRequest, getTransactionId);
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
                    throw new MediatorException("ResponseIsNull", (int)RsCodeType.InvalidServerResponse);

                Message message;
                Result result;
                List<ErrorItemWithValue> errors = null;



                if (response.Status == ((int)HubShaparakStatusType.Success).ToString())
                {
                    message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.SuccessResult);
                    result = Result.Create(message, response);
                    if (dispatcherMessage.GetExtraValue<bool>(MediatorConst.AutoVerify))
                    {
                        dispatcherMessage.SetExtraValue(MediatorConst.TransferConfirmation, TransferConfermationSyncOutputRequest.Create(response).ToSafeJson());
                        dispatcherMessage.SetExtraValue(MediatorConst.CardTransfer, result.ToSafeJson());
                    }
                }
                else
                {
                    if (response.Status == ((int)HubShaparakStatusType.InProcess).ToString())
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.InProcess);
                    else if (response.Status == ((int)HubShaparakStatusType.NotFound).ToString())
                        message = await requestManager.GetResultMessageByRsCode((int)RsCodeType.TransactionNotFound);

                    else
                        (message, errors) = await GenerateErrorList(requestManager, response);

                    result = Result.Create(message, null, errors);
                    dispatcherMessage.FlowState = false;
                }
                UpdateTransaction(dispatcherMessage, message, response, result);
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

        private static void CalculateHeader(DispatcherMessage dispatcherMessage, string auth)
        {
            var authorization = $"{MediatorConst.Basic} {Convert.ToBase64String(auth.ConvertToBytes())}";
            var headers = new Dictionary<string, string>()
                {
                    { MediatorConst.Authorization, authorization },
                };

            HeaderHelper.AddHeaders(dispatcherMessage, headers);
        }

        private void AddTransaction(DispatcherMessage dispatcherMessage, ILogger logger, InputRequest inputRequest, GetTranasctionModel getTransactionId)
        {
            var transactionObj = new TransferCardTransaction
            {
                TransactionId = getTransactionId.TransactionId,
                MerchantId = inputRequest.AcceptorCode,
                Amount = inputRequest.Amount,
                SecurityControl = inputRequest.SecurityControl.ToSafeString(),
                HashDestinationPAN = CommonHelper.HashSha256(inputRequest.DestinationPAN, logger),
                MaskDestinationPAN = CommonHelper.MaskData(inputRequest.DestinationPAN),
                TermId = inputRequest.TerminalNumber,
                TerminalType = inputRequest.TerminalType.ToSafeString(),
                ClientIp = inputRequest.SourceAddress,
                SpecialNumber = inputRequest.SpecialNumber,
                ApprovalCode = inputRequest.ApprovalCode,
                IsShaparak = true,
                AutoVerify = inputRequest.AutoVerify.ToSafeBool(),
                CardId = inputRequest.CardId
            };
            var transaction = new Transaction<TransferCardTransaction>(getTransactionId.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.PayOrder);
            dispatcherMessage.Transactions.Add(transaction);
        }
        private void UpdateTransaction(DispatcherMessage dispatcherMessage, Message message, Response response, Result result)
        {
            var lastTransaction = dispatcherMessage.Transactions.Last();
            lastTransaction.RsCode = message.RsCode;
            var transferCardTransaction = (TransferCardTransaction)lastTransaction.TransactionObject;
            transferCardTransaction.ReferenceNumber = response.Rrn;
            transferCardTransaction.Error = response.Errors.ToSafeJson();
            transferCardTransaction.SeqNumber = response.Stan.ToSafeInt();
            transferCardTransaction.SecurityFactor = response.SecurityFactor;
            transferCardTransaction.AdditionalResponseData = response.AdditionalResponseData;
            transferCardTransaction.IsSuccess = message.RsCode == (int)RsCodeType.SuccessResult;
            transferCardTransaction.TransactionDate = response.TransactionDate.GetLocalTimeFromUtcByMilliSec();
            transferCardTransaction.RegistrationDate = response.RegistrationDate.GetLocalTimeFromUtcByMilliSec();
            transferCardTransaction.ShaparakTID = result?.ResultData?.ShaparakTID;
        }

        private async Task<(Message rootMessage, List<ErrorItemWithValue> errors)> GenerateErrorList(IRequestManager requestManager, Response response)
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
                message = await requestManager.GetThirdPartyResultMessagesOrSelectRsCode(MediatorConst.SourceName, error.ErrorCode);

                if (message.RsCode == (int)RsCodeType.InvalidServerResponse && !string.IsNullOrWhiteSpace(error.ErrorDescription))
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

        private static Dictionary<string, string> ExtractInputProperties()
        {
            return new Dictionary<string, string>
            {
               { "acceptorCode" , $"{nameof(InputRequest.AcceptorCode)}" },
               { "amount" , $"{nameof(InputRequest.Amount)}"},
               { "approvalCode" , $"{nameof(InputRequest.ApprovalCode)}"},
               { "sourcePAN" , $"{nameof(InputRequest.CardId)}"},
               { "cvv2" , $"{nameof(InputRequest.Cvv2)}"},
               { "destinationPAN" , $"{nameof(InputRequest.DestinationPAN)}"},
               { "expiryDate" , $"{nameof(InputRequest.ExpierDate)}"},
               { "localization" , $"{nameof(InputRequest.Localization)}"},
               { "pin" , $"{nameof(InputRequest.Pin)}"},
               { "securityControl" , $"{nameof(InputRequest.SecurityControl)}"},
               { "sourceAddress" , $"{nameof(InputRequest.SourceAddress)}"},
               { "referenceNumber" , $"{nameof(InputRequest.SpecialNumber)}"},
               { "terminalNumber" , $"{nameof(InputRequest.TerminalNumber)}"},
               { "terminalType" , $"{nameof(InputRequest.TerminalType)}"},
               { "trackingNumber" , $"{nameof(InputRequest.TransactionId)}"}
            };
        }
        #endregion
    }
}
