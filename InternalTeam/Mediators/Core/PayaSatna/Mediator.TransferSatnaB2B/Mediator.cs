using Apache.NMS;
using Mediator.TransferSatnaB2B.Models;
using Microsoft.Extensions.Logging;
using Polly;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.MessageStuff;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.TransferSatnaB2B
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var hasStaticValue = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewSatnaSystemB2B", out var isNewSatnaStaticValue);
                bool isNewSatnaSystem = hasStaticValue && isNewSatnaStaticValue.ToSafeBool();

                var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();

                var mediatorOptions = dispatcherMessage.ApiOptions;
                var username = mediatorOptions["CoreHttpUsecaseRunnerUsername"];
                var password = mediatorOptions["CoreHttpUsecaseRunnerPassword"];
                var currentBranch = mediatorOptions["CoreHttpUsecaseRunnerCurrentBranchSatna"];
                var ip = mediatorOptions["CoreHttpUsecaseRunnerIP"];
                if (!isNewSatnaSystem)
                {
                    dispatcherMessage.X_Www_Form_Urlencoded_Content = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
                                                                       <list version=""2"">
                                                                           <usecases username=""{username}"" password=""{password}"" ip=""{ip}"" currentBranch=""{currentBranch}"">
                                                                               <usecase name=""register-b2b-message"" transactionId=""{requestModel.TransactionId}"">
                                                                                   <parameter type=""constant"" value=""{requestModel.MoneySourceAccount}"" key=""moneySourceAccount""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.Amount}"" key=""cost""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.DestBankCode}"" key=""destBankCode""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.MessageCode}"" key=""messageCode""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.Detail}"" key=""detail""/>
                                                                                   <parameter type=""constant"" value=""{requestModel.CodeDetail}"" key=""codeDetail""/>
                                                                               </usecase>
                                                                           </usecases>
                                                                       </list>";
                    dispatcherMessage.ContentType = "application/x-www-form-urlencoded";
                }

                else
                {
                    var outputRequestModel = OutputRequestModel.CreateRequestModel(requestModel, dispatcherMessage, logger);

                    dispatcherMessage.QueueRequest = ExternalQueueRequestModel.Create(
                        requestId: dispatcherMessage.RequestId,
                        connectionName: dispatcherMessage.ApiOptions["ESB-B2BSatna-QueueConnectionName"],
                        connectionUriString: dispatcherMessage.ApiOptions["ESB-B2BSatna-ConnectionUriString"], //"failover:(tcp://10.100.6.116:61618,tcp://10.100.6.117:61618)",
                        content: outputRequestModel,
                        writeQueue: "B2BSatnaTransferInput",
                        readQueue: "B2BSatnaTransferOutput",
                        isAsync: false,
                        requestTimeout: dispatcherMessage.GetRequestTimeout(),
                        consumerListenerIsActive: true,
                        readWriteMode: QueueRequestReadWrite.TextMessage,
                        acknowledgementMode: AcknowledgementMode.ClientAcknowledge,
                        username: dispatcherMessage.ApiOptions["ESB-B2BSatna-QueueUsername"],
                        password: dispatcherMessage.ApiOptions["ESB-B2BSatna-QueuePassword"],
                        extraData: null,
                        sendNmsReplyTo: true,
                        priority: MsgPriority.VeryHigh);

                    dispatcherMessage.QueueRequest.properties = new()
                    {
                        new (ActiveMqPropertyType.String, "RequestId", dispatcherMessage.RequestId)
                    };
                }
                
                await AddTransactionAsync(dispatcherMessage, requestModel, currentBranch, isNewSatnaSystem);
            }
            catch (MediatorException) { throw; }
            catch (Exception ex)
            {
                logger.MediatorInFlowCatch(ex.Message, ex);
                throw new MediatorException(ex.Message, 0);
            }
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var hasStaticValue = dispatcherMessage.StaticValues.TryGetValue("ESB-In-IsNewSatnaSystemB2B", out var isNewSatnaStaticValue);
                bool isNewSatnaSystem = hasStaticValue && isNewSatnaStaticValue.ToSafeBool();
                Message message;
                dynamic serializeResult = null;

                if (!isNewSatnaSystem)
                {


                    await Policy<dynamic>
                       .Handle<InvalidOperationException>()
                       .FallbackAsync(async (cancellationToken) => await Policy<dynamic>
                           .Handle<InvalidOperationException>()
                           .FallbackAsync(async secondCancellationToken => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<GeneralVO>())
                           .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<List>()))
                       .ExecuteAsync(async () => serializeResult = await dispatcherMessage.EndPointResponse.XmlDeserialize<RegisterB2BMessageServiceVO>());



                    if (serializeResult is RegisterB2BMessageServiceVO response)
                    {
                        message = await requestManager.GetThirdPartyResultMessages("Core", response.RsCode);
                        if (message.RsCode == 1)
                        {

                            var transactionId = UpdateSuccessTransactionAndGetTransactionId(dispatcherMessage, message, response);
                            dispatcherMessage.EndPointResponse = SetSuccessMessage(message, response, transactionId);
                        }
                        else
                        {
                            dispatcherMessage.EndPointResponse = SetUnsuccessMessage(message, response.ErrorMessage);
                            UpdateFailedTransaction(dispatcherMessage, message.RsCode, response.RsCode, response.ErrorMessage);
                        }
                    }
                    else if (serializeResult is List failedResponseModel)
                    {
                        message = await requestManager.GetThirdPartyResultMessages("Core", failedResponseModel.TransferMoneyReturnVO.RsCode);
                        dispatcherMessage.EndPointResponse = SetUnsuccessMessage(message, failedResponseModel.TransferMoneyReturnVO.ErrorMessage);
                        UpdateFailedTransaction(dispatcherMessage, message.RsCode, failedResponseModel.TransferMoneyReturnVO.RsCode, failedResponseModel.TransferMoneyReturnVO.ErrorMessage);
                    }
                    else
                    {
                        var model = serializeResult as GeneralVO;
                        message = await requestManager.GetThirdPartyResultMessages("Core", model.rsCode);
                        dispatcherMessage.EndPointResponse = SetUnsuccessMessage(message, model.errorMessage);
                        UpdateFailedTransaction(dispatcherMessage, message.RsCode, model.rsCode, model.errorMessage);

                    }
                }
                else
                {
                    serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<NewSatnaResponseModel>();
                    if (serializeResult != null && serializeResult.IsSuccess)
                    {
                        SetSuccessMessage(dispatcherMessage, serializeResult);
                        var transactionId = UpdateSuccessTransactionAndGetTransactionId(dispatcherMessage, serializeResult, true);

                    }

                    else if(serializeResult != null && !serializeResult.IsSuccess)
                    {
                        if (serializeResult != null && serializeResult.IsSuccess)
                        {
                            SetUnsuccessMessage(dispatcherMessage, serializeResult);
                        }
                        UpdateFailedTransaction(dispatcherMessage, serializeResult.RsCode, serializeResult.RsCode, serializeResult.Message, true);
                    }
                }

                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch(ex.Message, ex);
                throw new MediatorException("OutflowExc", 0);
            }

        }


        #region PrivateMethod

        private static void SetUnsuccessMessage(DispatcherMessage dispatcherMessage, dynamic serializeResult)
        {
            dispatcherMessage.EndPointResponse = new
            {
                serializeResult.IsSuccess,
                serializeResult.Message,
                serializeResult.RsCode,
            }.ToJson();
        }

        private static void SetSuccessMessage(DispatcherMessage dispatcherMessage, dynamic serializeResult)
        {
            dispatcherMessage.EndPointResponse = new
            {
                serializeResult.IsSuccess,
                serializeResult.Message,
                serializeResult.TransactionId,
                serializeResult.RsCode,
                ResultData = new
                {
                    serializeResult.Cost,
                    serializeResult.CreationDate,
                    serializeResult.CreationTime,
                    serializeResult.CurrencyId,
                    serializeResult.DestBankCode,
                    serializeResult.Detail,
                    serializeResult.MoneySourceAccount,
                    serializeResult.ReferenceNumber,
                    serializeResult.SrcBankCode,
                    serializeResult.MessageCode,
                    serializeResult.MessageTitle,
                    serializeResult.TransactionNumber,
                    serializeResult.Status,
                    serializeResult.TransactionCode

                }
            }.ToJson();
        }

        private string SetSuccessMessage(Message message, RegisterB2BMessageServiceVO esbCustomerAddressVO, string transactionId)
        {
            return new
            {
                IsSuccess = true,
                Message = message.FaMessage,
                TransactionId = transactionId,
                message.RsCode,

                ResultData = new
                {
                    esbCustomerAddressVO.Cost,
                    esbCustomerAddressVO.CreationDate,
                    esbCustomerAddressVO.CreationTime,
                    esbCustomerAddressVO.CurrencyId,
                    esbCustomerAddressVO.DestBankCode,
                    esbCustomerAddressVO.Detail,
                    esbCustomerAddressVO.MoneySourceAccount,
                    esbCustomerAddressVO.ReferenceNumber,
                    esbCustomerAddressVO.SrcBankCode,
                    esbCustomerAddressVO.MessageCode,
                    esbCustomerAddressVO.MessageTitle,
                    esbCustomerAddressVO.TransactionNumber,
                    esbCustomerAddressVO.Status,
                    esbCustomerAddressVO.TransactionCode
                }
            }.ToJson();
        }
        private string SetUnsuccessMessage(Message message, string errorMessage)
        {
            return new
            {
                IsSuccess = false,
                Message = errorMessage,
                message.RsCode,
            }.ToJson();
        }

        private async Task AddTransactionAsync(IDispatcherMessage dispatcherMessage, InputRequestModel request, string currentBranch, bool isNewSatna = false)
        {
            var getTran = await dispatcherMessage.GetTransactionIdVer02(request.TransactionId);
            if (!getTran.IsSuccess)
                throw new MediatorException("Check input TrxId or BTM", getTran.RsCode);

            string accessToken = string.Empty;
            if (dispatcherMessage.RequestHeaders.ContainsKey("accessToken"))
                accessToken = dispatcherMessage.RequestHeaders["accessToken"].First();

            var transactionObj = new SatnaB2BTransaction
            {
                TransactionId = getTran.TransactionId,
                MoneySourceAccount = request.MoneySourceAccount,
                Amount = request.Amount,
                DestBankCode = request.DestBankCode,
                Branch = currentBranch,
                IsNewSatna = isNewSatna,
                MetaData = string.IsNullOrEmpty(accessToken) ? null : new
                {
                    AccessToken = accessToken
                }.ToJson()
            };
            var transaction = new ServiceBus.ApiGateway.Core.Business.TransactionModels.Transaction<SatnaB2BTransaction>(getTran.TransactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.SatnaB2B);
            dispatcherMessage.Transactions.Add(transaction);
        }

        private string UpdateSuccessTransactionAndGetTransactionId(IDispatcherMessage dispatcherMessage, Message message, RegisterB2BMessageServiceVO model, bool isNewSatna = false)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = message.RsCode;
            var transactionObject = (SatnaB2BTransaction)transaction.TransactionObject;

            transactionObject.IsSuccess = true;
            transactionObject.ErrorCode = model.RsCode;
            transactionObject.Message = message.FaMessage;
            transactionObject.ReferenceNumber = model.ReferenceNumber;
            transactionObject.TransactionNumber = model.TransactionNumber;
            transactionObject.TransactionCode = model.TransactionCode;
            transactionObject.IsNewSatna = isNewSatna;

            return transactionObject.TransactionId;
        }

        private string UpdateSuccessTransactionAndGetTransactionId(IDispatcherMessage dispatcherMessage, NewSatnaResponseModel model, bool isNewSatna )
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = model.RsCode;
            var transactionObject = (SatnaB2BTransaction)transaction.TransactionObject;

            transactionObject.IsSuccess = true;
            transactionObject.ErrorCode = model.RsCode.ToSafeString();
            transactionObject.Message = model.Message;
            transactionObject.ReferenceNumber = model.ReferenceNumber;
            transactionObject.TransactionNumber = model.TransactionNumber;
            transactionObject.TransactionCode = model.TransactionCode;
            transactionObject.IsNewSatna = isNewSatna;

            return transactionObject.TransactionId;
        }

        private void UpdateFailedTransaction(IDispatcherMessage dispatcherMessage, int esbRsCode, string modelRsCode, string erorMessage, bool isNewSatna = false)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.RsCode = esbRsCode;

            var transactionObject = (SatnaB2BTransaction)transaction.TransactionObject;
            transactionObject.IsSuccess = false;
            transactionObject.ErrorCode = modelRsCode;
            transactionObject.Message = erorMessage;
            transactionObject.IsNewSatna = isNewSatna;
        }
        #endregion
    }
}
