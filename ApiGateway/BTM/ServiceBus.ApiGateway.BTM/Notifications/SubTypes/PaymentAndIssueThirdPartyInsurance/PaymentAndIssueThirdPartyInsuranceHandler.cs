using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using BTM.ApplicationService.Temp.Business;
using BTM.Domain.Notifications;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System.Threading.Tasks;
using System;
using BTM.ApplicationService.Temp.Helpers;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using Microsoft.EntityFrameworkCore;
using Newtonsoft.Json.Linq;
using BTM.Domain.PaymentAndIssueThirdPartyInsuranceTransactions;
using BTM.Domain.ReverseJobInfos;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PaymentAndIssueThirdPartyInsurance
{
    public class PaymentAndIssueThirdPartyInsuranceHandler : NotificationHandler<PaymentAndIssueThirdPartyInsuranceMessage>
    {
        public PaymentAndIssueThirdPartyInsuranceHandler(INotifManager notifManager, ILogger<NotificationHandler<PaymentAndIssueThirdPartyInsuranceMessage>> logger,
            Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var revResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId}- Try to PaymentAndIssueThirdPartyInsurance Notif Id: {notif.Id}");
                using (var dc = new TransactionsContext())
                {
                    var body = notif.Body.JsonDeserialize<Core.Business.TransactionModels.NotifTransaction>()?.Body;
                    if (!string.IsNullOrWhiteSpace(body))
                    {
                        var notifJobInfo = await dc.Notifications.FirstOrDefaultAsync(a => a.RequestId == notif.RequestId);
                        var transaction = await dc.Transactions.FirstOrDefaultAsync(a => a.TransactionId == notif.Id);

                        var minutes = Options.Job.Notification.PaymentAndIssueInsuranceNotification.RetryTime;
                        var durationTime = notifJobInfo.InsertDate.AddSeconds(minutes);

                        if (durationTime > DateTime.Now)
                        {
                            var callResponse = await NotifManager.DoPaymentAndIssueThirdPartyInsurance(notif.RequestId, body, QueueExecutorZoneManager.Deserialize(transaction.EsbRequestZone),
                                Options.Core.Url.GetEndPointAddress(notif.EndPointAddress, Options.UseDbHost));
                            revResult = callResponse.result;
                            var desesializedResponse = callResponse.Response.JsonDeserialize<JObject>();
                            var rsCode = desesializedResponse.SelectToken("RsCode").ToSafeInt();
                            var isSuccess = desesializedResponse.SelectToken("IsSuccess").ToSafeBool();
                            if (desesializedResponse != null && isSuccess && Options.Job.Notification.PaymentAndIssueInsuranceNotification.SuccessRsCodes.Contains(rsCode.ToSafeString())) //rsCode == 1)
                            //success => transaction.state = 1, new record to paymentAndIsssueTransaction, 
                            {
                                var billPaymentTransactionObject = await dc.BillPaymentTransactions.FirstOrDefaultAsync(a => a.TransactionId == notif.Id);

                                var NotificationRequest = notif.Body.JsonDeserialize<Notification>();
                                var desesializedRequest = NotificationRequest.Body.JsonDeserialize<JObject>();
                                transaction.State = TransactionState.Success;
                                transaction.ResponseBody = callResponse.Response;
                                await dc.PaymentAndIssueThirdPartyInsuranceTransactions.AddAsync(new PaymentAndIssueThirdPartyInsuranceTransaction
                                {
                                    TransactionId = notif.Id,
                                    ErrorCode = rsCode.ToSafeString(),
                                    RsCode = rsCode,
                                    IsSuccess = isSuccess,
                                    Transaction = transaction,
                                    TransactionType = TransactionKind.PaymentAndIssueThirdPartyInsurance,
                                    Amount = desesializedRequest.SelectToken("Amount") != null ? decimal.Parse(desesializedRequest.SelectToken("Amount").ToString()) : 0,
                                    PaymentId = desesializedRequest.SelectToken("PaymentId").ToSafeString(),
                                    DestCommandID = desesializedRequest.SelectToken("DestCommandID").ToSafeInt(),
                                    CardNumber = desesializedRequest.SelectToken("CardNumber").ToSafeString(),
                                    BillIdentificationArg = desesializedRequest.SelectToken("BillIdentificationArg").ToSafeString(),
                                    PaymentIdentificationArg = desesializedRequest.SelectToken("PaymentIdentificationArg").ToSafeString(),
                                    Terminal = desesializedRequest.SelectToken("Terminal").ToSafeString(),
                                    SeqNumber = billPaymentTransactionObject.SeqNumber,
                                    RefrenceNumber = billPaymentTransactionObject.ReferenceNumber,
                                    TransDate = billPaymentTransactionObject.TransDate,
                                    FlowIndex = 1,
                                    RequestZone = null,
                                    DestinationZone = notif.RequestZone.ToSafeString(),
                                    Message = desesializedResponse.SelectToken("Message").ToSafeString(),
                                    CreateDateTime = DateTime.Now,
                                    RequestId = transaction.RequestId,
                                    BaseDateTime = transaction.InsertDate,
                                }); logger.LogInformation($@"PaymentAndIssueThirdPartyInsurance DbModel created TrxId:{notif.Id}");

                                var result = await dc.SaveChangesAsync() > 0;

                                if (result)
                                    logger.LogInformation($@"PaymentAndIssueThirdPartyInsurance Tbl Updated.");
                                else
                                    logger.LogError($@"PaymentAndIssueThirdPartyInsurance Tbl failed Update TrxId:{notif.Id}");

                            }
                            await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));
                            await dc.SaveChangesAsync();
                        }
                        else // reach to max try. add reverse billpayment
                        {
                            notif.RetryCount = Options.Job.Notification.MaxTryCount + 1;
                            logger.LogInformation("TransactionReachedToMaxNotifTime");
                            if (transaction == null)
                                logger.LogWarning($@"Trx Not Found: {notif.Id}");
                            else
                            {
                                switch (transaction.State)
                                {
                                    case TransactionState.Reversed:
                                        logger.LogInformation($@"Trx already been Reversed.");
                                        return true;
                                    case TransactionState.Reversing:
                                        logger.LogInformation($@"Trx already Reversing.");
                                        return true;
                                }

                                if (!await dc.ReverseJobInfos.AsNoTracking().AnyAsync(a => a.TransactionId == notif.Id))
                                {
                                    var reverseJobInfo = new ReverseJobInfo
                                    {
                                        RetryCount = 0,
                                        TransactionId = transaction.TransactionId,
                                        CreateDateTime = DateTime.Now,
                                        EsbRequestZone = transaction.EsbRequestZone,
                                        RequestUrl = transaction.RequestUrl,
                                        ModuleId = transaction.ModuleId,
                                        ModuleApiId = transaction.ModuleApiId,
                                        RequestId = notif.RequestId
                                    };
                                    await dc.ReverseJobInfos.AddAsync(reverseJobInfo);

                                    transaction.State = transaction.State != TransactionState.Verified ? TransactionState.Reversing : TransactionState.Verified;

                                    logger.LogInformation($@"ReverseJob DbModel created TrxId: {transaction.TransactionId}");

                                    var result = await dc.SaveChangesAsync() > 0;

                                    if (result)
                                        logger.LogInformation($@"ReverseJob Tbl Updated.");
                                    else
                                        logger.LogError($@"ReverseJob Tbl failed Update TrxId: {transaction.TransactionId}");
                                }
                            }

                        }
                    }
                    else
                        logger.LogWarning($"RId-{notif.RequestId} - body is empty");
                }

            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
            }
            logger.LogInformation($"RId-{notif.RequestId} - Res: {revResult}.");
            return revResult;
        }
    }

}
