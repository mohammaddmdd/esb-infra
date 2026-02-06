using Mediator.In.Edgham.Ghavamin.InstallmentPayment.Models;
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
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Mediator.In.Edgham.Ghavamin.InstallmentPayment
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var loanNumber = dispatcherMessage.GetExtraValue<string>("ContractNumber");

                var isCalledFromNotificationOrPure = string.IsNullOrEmpty(loanNumber);
                if (isCalledFromNotificationOrPure)
                {
                    try
                    {
                        var notificationRequestModel = await dispatcherMessage.DeserializeBody<NotificationRequestModel>();
                        var installmentPaymentRequestModel = notificationRequestModel.Body.JsonDeserialize<RequestModel>();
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

                RequestModel PureRequestModel = await dispatcherMessage.DeserializeBody<RequestModel>();

                if (!isCalledFromNotificationOrPure)
                {
                    AddExtraDataToIssueDocTransaction(dispatcherMessage, loanNumber);
                    dispatcherMessage.SetExtraValue("TId", PureRequestModel.TransactionId);
                }

                dispatcherMessage.SetExtraValue("RequestModel", PureRequestModel);
                GenerateGhavaminRequest(dispatcherMessage, PureRequestModel);
                dispatcherMessage.ContentType = "application/json";
                dispatcherMessage.HttpMethod = HttpMethodType.Post;
            }
            catch (MediatorException ex)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch(exception.Message, exception);
                throw new MediatorException("InFlowException", 0);
            }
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
                        await SetSuccessfulResult(dispatcherMessage, requestManager, documentNumber, transactionCode);

                        if (responseModel.RsCode != 0)
                        {
                            if (!isCalledFromNotification)
                                CreateNotificationTransaction(dispatcherMessage);
                            else
                                logger.MediatorOutFlowData("NotificationCallFailedButRetunrSuccess" + dispatcherMessage.StatusCode);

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
                        dispatcherMessage.EndPointResponse = ResultModel.Set(message);
                    }
                    else
                    {
                        await SetSuccessfulResult(dispatcherMessage, requestManager, documentNumber, transactionCode);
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


        #region Private Methods
        private static void GenerateGhavaminRequest(DispatcherMessage dispatcherMessage, RequestModel requestModel)
        {
            var username = dispatcherMessage.ApiOptions["GhavaminUserName"];
            var password = dispatcherMessage.ApiOptions["GhavaminPassword"];
            dispatcherMessage.RequestHeaders.Add("Authorization", new[] { $"Basic {Convert.ToBase64String((username + ":" + password).ConvertToBytes())}" });
            dispatcherMessage.SecondaryBodyBytes = new
            {
                GhestAmount = requestModel.Amount,
                LoanNumber = requestModel.ContractNumber,
                requestModel.UID,
            }.ToJson().ConvertToBytes();
        }
        private void AddExtraDataToIssueDocTransaction(DispatcherMessage dispatcherMessage, string contractNumber)
        {
            var transaction = dispatcherMessage.Transactions.Last();
            transaction.ExtraData = new { ContractNumber = contractNumber }.ToJson();
        }
        private void CreateNotificationTransaction(IDispatcherMessage dispatcherMessage)
        {
            var transactionId = dispatcherMessage.GetExtraValue<string>("TId");
            var requestModel = dispatcherMessage.GetExtraValue<RequestModel>("RequestModel");
            var transactionObj = new NotifTransaction
            {
                Id = transactionId,
                Body = requestModel.ToJson(),
                NotifKind = NotificationKind.GhavaminInstallmentPayment,
                RetryCount = 0
            };
            var notifObject = new Transaction<NotifTransaction>(transactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Notification);
            notifObject.RsCode = 1;
            dispatcherMessage.Transactions.Add(notifObject);
        }
        private static async Task SetFailedResponse(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ResponseModel responseModel = null)
        {
            var message = await requestManager.GetResultMessageByRsCode(0);
            message.FaMessage = responseModel.Message;
            dispatcherMessage.EndPointResponse = ResultModel.Set(message);
        }
        private static async Task SetSuccessfulResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, string documentNumber, string transactionCode)
        {
            Message message = await requestManager.GetResultMessageByRsCode(1);
            dispatcherMessage.EndPointResponse = ResultModel.Set(message, documentNumber, transactionCode);
        }
        private static async Task SetPureResult(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ResponseModel responseModel)
        {
            var isSuccess = responseModel.RsCode == 0;
            var rsCode = isSuccess ? 1 : 0;
            Message message = await requestManager.GetResultMessageByRsCode(rsCode);
            message.FaMessage = isSuccess ? message.FaMessage : responseModel.Message;
            message.RsCode = rsCode;
            dispatcherMessage.EndPointResponse = PureResultModel.SetPureResult(message);
        }
        #endregion
    }
}
