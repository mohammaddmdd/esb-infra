using System;
using System.Linq;
using System.Net;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Core.Business.Cache;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.LogExtensions;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.RequestHandler;
using Mediator.In.Insurance.SodoorShakhsSales.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace Mediator.In.Insurance.SodoorShakhsSales
{
    public class Mediator : IMediator
    {
        public async Task MediateInFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                var cookie = dispatcherMessage.GetExtraValue<string>("Cookie");
                if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.Ipg.BillPayment"))
                {
                    var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
                    var billPaymentResult = dispatcherMessage.GetExtraValue<string>($@"RESPONSE-MEDIATOR.IPG.BILLPAYMENT");
                    var billPayment = billPaymentResult?.JsonDeserialize<BillPaymentResultModel>();

                    if (string.IsNullOrEmpty(billPaymentResult) || !billPayment.IsSuccess)
                        dispatcherMessage.EndPointResponse = BillPaymentResultModel.Set(billPayment);
                    else
                    {
                        SendRequestToInsurance(dispatcherMessage, cookie, requestModel.PaymentId);
                            await AddTransactionAsync(dispatcherMessage, billPayment, requestModel);
                    }
                }
                else
                {
                    var notificationRequestModel = await dispatcherMessage.DeserializeBody<NotificationRequestModel>();
                    var requestModel = notificationRequestModel.Body.JsonDeserialize<InputRequestModel>();
                    dispatcherMessage.BodyBytes = requestModel.ToJson().ConvertToBytes();
                    logger.MediatorInFlowData("MediatorCalledByNotification");
                    SendRequestToInsurance(dispatcherMessage, cookie, requestModel.PaymentId);

                }
            }
            catch (MediatorException)
            {
                throw;
            }
            catch (Exception exception)
            {
                logger.MediatorInFlowCatch("UnhandleInFlowException", exception);
                throw new MediatorException("UnhandleInFlowException", 0);
            }
        }


        public async Task MediateOutFlow(DispatcherMessage dispatcherMessage, ILogger logger, IRequestManager requestManager, IBackendCacheService cacheService)
        {
            try
            {
                if (dispatcherMessage.StatusCode == HttpStatusCode.OK)
                {
                    var serializeResult = dispatcherMessage.EndPointResponse.JsonDeserialize<ResponseModel>();
                    await ExtendSessionCacheTime(dispatcherMessage, cacheService);
                    if(serializeResult != null)
                    {
                        if (serializeResult.Success)
                            await SuccessAction(dispatcherMessage, requestManager, serializeResult);
                        else if (serializeResult.Validations.FirstOrDefault()?.ErrMsgKey?.ToLower().ToSafeString() == "sodoorgharardadbimehparameterdto_uuid_sader_shodeh")
                            await SuccessAction(dispatcherMessage, requestManager, serializeResult);
                        else
                            await FailedAction(dispatcherMessage, requestManager, 1651, serializeResult);
                    }
                    else await SuccessAction(dispatcherMessage, requestManager);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.Unauthorized)
                {
                    logger.MediatorOutFlowData("UnAuthorized");
                    await FailedAction(dispatcherMessage, requestManager, 4127);
                    if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.Ipg.BillPayment"))
                        CreateNotificationTransaction(dispatcherMessage);
                    else
                        await ClearDependentCacheAndMoveBackward(cacheService, dispatcherMessage);
                }
                else if (dispatcherMessage.StatusCode == HttpStatusCode.RequestTimeout)
                {
                    logger.MediatorOutFlowData("RequestTimeout");
                    await FailedAction(dispatcherMessage, requestManager, 4127);
                    if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.Ipg.BillPayment"))
                        CreateNotificationTransaction(dispatcherMessage);
                }
                else
                    await FailedAction(dispatcherMessage, requestManager, 0);
                dispatcherMessage.ContentType = "application/json";
            }
            catch (Exception ex)
            {
                logger.MediatorOutFlowCatch("OutFlowException", ex);
                throw new MediatorException("OutFlowException", 0);
            }
        }

        #region Private Methods
        private void SendRequestToInsurance(IDispatcherMessage dispatcherMessage, string cookie, string refid)
        {
            AddSessionToHeader(dispatcherMessage, cookie);
            dispatcherMessage.EndPointModel.EndPointUri += @$"/{refid}";
            dispatcherMessage.HttpMethod = HttpMethodType.Get;
            dispatcherMessage.ContentType = "application/json";
        }
        private static async Task SuccessAction(DispatcherMessage dispatcherMessage, IRequestManager requestManager, ResponseModel serializeResult = null)
        {
            var message = await requestManager.GetResultMessageByRsCode(1);
            dispatcherMessage.EndPointResponse = ResultModel.Set(message, serializeResult);
            UpdateTransaction(dispatcherMessage, message);
        }
        private static async Task FailedAction(DispatcherMessage dispatcherMessage, IRequestManager requestManager, int rsCode, ResponseModel serializeResult = null)
        {
            var message = await requestManager.GetResultMessageByRsCode(rsCode);
            if (serializeResult != null)
                dispatcherMessage.EndPointResponse = ResultModel.Set(message, serializeResult);
            else
                dispatcherMessage.EndPointResponse = ResultModel.Set(message);
            if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.Ipg.BillPayment"))
            {
                if (rsCode == 4127)
                    dispatcherMessage.AllowUpdateTranactionState = false;
                else
                    dispatcherMessage.ReverseActivation = true;
                UpdateTransaction(dispatcherMessage, message);

            }
        }
        private static async Task ExtendSessionCacheTime(DispatcherMessage dispatcherMessage, IBackendCacheService cacheService)
        {
            var sessionId = dispatcherMessage.GetExtraValue<string>("Cookie");
            var expiry = dispatcherMessage.ApiOptions["InsuranceSessionIdExpireDate"];
            await cacheService.SetAsync("InsuranceSessionIdKey", sessionId,
           TimeSpan.FromMinutes(double.Parse(expiry)));
        }
        private void AddSessionToHeader(IDispatcherMessage dispatcherMessage, string Cookie)
        {
            if (!dispatcherMessage.RequestHeaders.ContainsKey("Cookie"))
                dispatcherMessage.RequestHeaders.Add("Cookie", new[] { Cookie });
            else
                dispatcherMessage.RequestHeaders["Cookie"] = new[] { Cookie };
        }
        private async Task ClearDependentCacheAndMoveBackward(IBackendCacheService cacheService, DispatcherMessage dispatcherMessage)
        {
            await cacheService.DeleteKey("InsuranceSessionIdKey");
            dispatcherMessage.CallBackMediator = dispatcherMessage.GetMediatorName();
            dispatcherMessage.MediatorIndex = dispatcherMessage.MediatorNamespaces.IndexOf("Mediator.In.Insurance.InsuranceServicesLogin");
        }
        private async Task AddTransactionAsync(DispatcherMessage dispatcherMessage, BillPaymentResultModel billPayment, InputRequestModel requestModel)
        {
            var checkTransResponse = await dispatcherMessage.GetTransactionIdVer02();
            if (!checkTransResponse.IsSuccess)
                throw new MediatorException("Check input TrxId or BTM", checkTransResponse.RsCode);


            var PaymentAndIssueThirdPartyInsuranceDetail = new PaymentAndIssueThirdPartyInsuranceTransaction
            {
                PaymentId = requestModel.PaymentId,
                SeqNumber = billPayment.SeqNumber.ToSafeString(),
                TransDate = billPayment.TransDate != null?(DateTime?)DateTime.Parse(billPayment.TransDate): null,
                RefrenceNumber = billPayment.RefrenceNumber.ToSafeString(),
                DestCommandID = requestModel.DestCommandID,
                CardNumber = requestModel.CardNumber,
                BillIdentificationArg = requestModel.BillIdentificationArg,
                PaymentIdentificationArg = requestModel.PaymentIdentificationArg,
                Terminal = requestModel.Terminal,
                TransactionId = requestModel.TransactionId,
                Amount = requestModel.Amount,
            };
            dispatcherMessage.Transactions.Add(new Transaction<PaymentAndIssueThirdPartyInsuranceTransaction>(checkTransResponse.TransactionId,
                dispatcherMessage.ClientId, PaymentAndIssueThirdPartyInsuranceDetail, TransactionKind.PaymentAndIssueThirdPartyInsurance));
        }
        private static void UpdateTransaction(IDispatcherMessage dispatcherMessage, Message message)
        {
            if (dispatcherMessage.MediatorNamespaces.Contains("Mediator.Ipg.BillPayment"))
            {
                var transaction = dispatcherMessage.Transactions.Last();
                transaction.RsCode = message.RsCode;
                var transactionObject = (PaymentAndIssueThirdPartyInsuranceTransaction)transaction.TransactionObject;
                transactionObject.IsSuccess = message.RsCode == 1;
                transactionObject.ErrorCode = message.RsCode.ToString();
                transactionObject.Message = message.FaMessage;
            }
        }
        private void CreateNotificationTransaction(IDispatcherMessage dispatcherMessage)
        {
            var requestModel = dispatcherMessage.BodyBytes.ConvertToString().JsonDeserialize<InputRequestModel>();
            var transactionId = requestModel.TransactionId;

            var transactionObj = new NotifTransaction
            {
                Id = transactionId,
                Body = requestModel.ToJson(),
                NotifKind = NotificationKind.PaymentAndIssueThirdPartyInsurance,
                RetryCount = 0
            };
            var notifObject = new Transaction<NotifTransaction>(transactionId, dispatcherMessage.ClientId, transactionObj, TransactionKind.Notification);
            notifObject.RsCode = 1;
            dispatcherMessage.Transactions.Add(notifObject);
        }

        #endregion
    }
}
