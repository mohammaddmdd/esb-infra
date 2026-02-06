using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using System.Transactions;
using Mediator.In.Edgham.Kowsar.InstallmentPayment.Models;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace Mediator.In.Edgham.Kowsar.InstallmentPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isCalledFromNotificationOrPure = string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("ContractNumber"));
                RequestModel requestModel = null;
                if (isCalledFromNotificationOrPure)
                {
                    try
                    {
                        var notificationRequestModel = await dispatcherMessage.DeserializeBody<NotificationRequestModel>();
                        var installmentPaymentRequestModel = notificationRequestModel.Body.JsonDeserialize<RequestModel>();
                        installmentPaymentRequestModel.UID = string.Empty;
                        dispatcherMessage.BodyBytes = installmentPaymentRequestModel.ToJson().ConvertToBytes();
                        logger.MediatorInFlowData("MediatorCalledByNotification");
                    }
                    catch
                    {
                        logger.MediatorInFlowData("PureMediatorCall");
                        dispatcherMessage.SetExtraValue("IsPure", true);
                    }
                }
                else
                {
                    var IssueDocumentEndPointResponse = dispatcherMessage.GetExtraValue<string>("IssueDocumentEndPointResponse");
                    if (!string.IsNullOrEmpty(IssueDocumentEndPointResponse))
                    {
                        var IssueDocumentEndPointResponseModel = IssueDocumentEndPointResponse.JsonDeserialize<IssueDocumentResponse>();
                        if (!IssueDocumentEndPointResponseModel.IsSuccess)
                        {
                            dispatcherMessage.FlowState = false;
                            dispatcherMessage.EndPointResponse = IssueDocumentEndPointResponseModel.ToJson();
                            return;
                        }
                    }
                }
                requestModel = await dispatcherMessage.DeserializeBody<RequestModel>();

                if (!isCalledFromNotificationOrPure)
                {
                    AddExtraDataToIssueDocTransaction(dispatcherMessage);
                    dispatcherMessage.SetExtraValue("TId", requestModel.TransactionId);
                }


                dispatcherMessage.SetExtraValue("RequestModel", requestModel);
                var username = dispatcherMessage.ApiOptions["KowsarApiUserName"];
                var password = dispatcherMessage.ApiOptions["KowsarApiPassword"];
                dispatcherMessage.RequestHeaders.Add("Authorization", new[] { $"Basic {Convert.ToBase64String((username + ":" + password).ConvertToBytes())}" });
                dispatcherMessage.SecondaryBodyBytes = new ProviderRequestModel
                {
                    bankName = requestModel.BankName,
                    contractNum = requestModel.ContractNumber,
                    numberOfInstallmentPaid = requestModel.InstallmentCount,
                    totalAmountPaid = requestModel.Amount,
                    branchCode = dispatcherMessage.ApiOptions["KowsarBranchCode"],
                    ip = dispatcherMessage.ApiOptions["KowsarIp"],
                    userName = dispatcherMessage.ApiOptions["KowsarUserName"],
                    uid = requestModel.UID
                }.ToJson().ConvertToBytes();
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
        }

        private void AddExtraDataToIssueDocTransaction(DispatcherMessage dispatcherMessage)
        {
            var contractNumber = dispatcherMessage.GetExtraValue<string>("ContractNumber");
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.ExtraData = new { ContractNumber = contractNumber }.ToJson();
        }

        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var isPure = dispatcherMessage.GetExtraValue<bool>("IsPure");
                var isCalledFromNotification = string.IsNullOrEmpty(dispatcherMessage.GetExtraValue<string>("ContractNumber"));
                var documentNumber = dispatcherMessage.GetExtraValue<string>("DocumentNumber");
                var transactionCode = dispatcherMessage.GetExtraValue<string>("TransactionCode");

                if (dispatcherMessage.IsSuccessStatusCode)
                {
                    var responseModel = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    if (isPure)
                        await SetPureResult(dispatcherMessage, requestManager, responseModel);
                    else
                    {

                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = SetSuccessResult(message, documentNumber, transactionCode);
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;

                        if (responseModel.OperationStatusCode != 0)
                        {
                            if (!isCalledFromNotification)
                                CreateNotificationTransaction(dispatcherMessage);
                            else
                                logger.MediatorOutFlowData("NotificationCall-FailedButRetunrSuccess" + dispatcherMessage.StatusCode);
                        }
                    }

                    dispatcherMessage.ContentType = "application/json";
                }
                else
                {
                    logger.MediatorOutFlowData("ServerError" + dispatcherMessage.StatusCode);
                    if (isPure)
                    {
                        var message = await requestManager.GetResultMessageByRsCode(805);
                        dispatcherMessage.EndPointResponse = new PureResultModel
                        {
                            IsSuccess = false,
                            Message = message.FaMessage,
                            RsCode = message.RsCode,
                            ResultData = null
                        }.ToJson();
                    }
                    else
                    {
                        var message = await requestManager.GetResultMessageByRsCode(1);
                        dispatcherMessage.EndPointResponse = SetSuccessResult(message, documentNumber, transactionCode);
                        dispatcherMessage.StatusCode = HttpStatusCode.OK;

                        if (!isCalledFromNotification)
                            CreateNotificationTransaction(dispatcherMessage);
                        else
                            logger.MediatorOutFlowData("NotificationCall-TimeoutButRetunrSuccess" + dispatcherMessage.StatusCode);
                    }
                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        private async Task SetPureResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ResponseModel responseModel)
        {
            var isSuccess = responseModel.OperationStatusCode == 0;
            var rsCode = isSuccess ? 1 : 0;
            var message = await requestManager.GetResultMessageByRsCode(rsCode);
            var resultMessage = isSuccess ? message.FaMessage : responseModel.MessagePersian;
            dispatcherMessage.EndPointResponse = new PureResultModel
            {
                IsSuccess = isSuccess,
                Message = resultMessage,
                RsCode = rsCode,
                ResultData = responseModel.ContractInfo
            }.ToJson();
        }

        private async Task SetFailedResponse(IDispatcherMessage dispatcherMessage, IRequestManager requestManager, ResponseModel responseModel = null)
        {
            var esbmessage = await requestManager.GetResultMessageByRsCode(0);

            var message = !string.IsNullOrEmpty(responseModel?.MessagePersian) ?
                          responseModel.MessagePersian :
                          !string.IsNullOrEmpty(responseModel?.MessageEnglish) ?
                          responseModel.MessageEnglish :
                          esbmessage.FaMessage;

            dispatcherMessage.EndPointResponse = new
            {
                IsSuccess = false,
                esbmessage.RsCode,
                Message = message

            }.ToJson();
        }

        private void CreateNotificationTransaction(IDispatcherMessage dispatcherMessage)
        {
            var transactionId = dispatcherMessage.GetExtraValue<string>("TId");
            var requestModel = dispatcherMessage.GetExtraValue<RequestModel>("RequestModel");
            var transactionObj = new NotifTransaction
            {
                Id = transactionId,
                Body = requestModel.ToJson(),
                NotifKind = NotificationKind.KowsarInstallmentPayment,
                RetryCount = 0
            };
            var notifObject = new Transaction<NotifTransaction>(transactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Notification);
            var issueResponse = dispatcherMessage.GetExtraValue<string>("IssueDocumentEndPointResponse").JsonDeserialize<IssueResponse>();
            dispatcherMessage.Transactions.Last().RsCode = issueResponse.RsCode;
            notifObject.RsCode = 1;
            dispatcherMessage.Transactions.Add(notifObject);
        }

        private string SetSuccessResult(Message message, string documentNumber, string transactionCode)
        {
            return new
            {
                IsSuccess = true,
                message.RsCode,
                Message = message.FaMessage,
                TransactionDate = DateTime.Now.Date.GetShamsiDateString().AddSlashToDateString() + " - " + DateTime.Now.ToString("hh:mm:ss"),
                DocumentNumber = documentNumber,
                TransactionCode = transactionCode
            }.ToJson();
        }
    }

    public class IssueResponse
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string Transactiondate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
    }

}