using BTM.ApplicationService.Temp.Business;
using BTM.Domain.Notifications;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using System.Threading.Tasks;
using System;
using System.Linq;
using BTM.ApplicationService.Temp.Helpers;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Paya
{
    public class PayaNotificationHandler : NotificationHandler<PayaNotificationMessage>
    {
        public PayaNotificationHandler(INotifManager notifManager, ILogger<NotificationHandler<PayaNotificationMessage>> logger,
            Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var notifResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId} - Try to PayaNotif");
                using (var dc = new TransactionsContext())
                {
                    var payaTransaction = dc.PayaTransactions.FirstOrDefault(w => w.TransactionId == notif.Id && w.IsSuccess && w.TransactionType == TransactionKind.Paya);
                    var metadata = payaTransaction?.MetaData.ToSafeString().DecryptText(Options.Esb.SymmetricKey)?.JsonDeserialize<MetaData>();
                    var endToEndId = payaTransaction?.EndToEndId;
                    var branch = payaTransaction?.Branch;
                    var isAchCall = (payaTransaction.IsNewPaya is not null && payaTransaction.IsNewPaya.HasValue ? payaTransaction.IsNewPaya.Value : false);
                    var checkIsNewPaya = Options.Esb.CheckIsNewPaya;


                    logger.LogInformation($"RId-{notif.RequestId} - PayaNotif EndToEndId: {endToEndId}, isNewPaya: {isAchCall}, CheckIsNewPaya: {checkIsNewPaya}");

                    string response = string.Empty;
                    if (!checkIsNewPaya || isAchCall)
                    {
                        var callResponse = await NotifManager.DoPayaSendNotifAch(
                            notif.RequestId,
                            notif.Id);

                        response = callResponse.Response;
                        notifResult = callResponse.result;
                    }
                    else
                    {
                        if (!string.IsNullOrWhiteSpace(endToEndId))
                        {
                            var callResponse = await NotifManager.DoPayaSendNotif(
                                notif.RequestId,
                                endToEndId,
                                QueueExecutorZoneManager.Deserialize(notif.RequestZone, notif.DestinationZone),
                                Options.Core.Url.GetEndPointAddress(notif.EndPointAddress, Options.UseDbHost),
                                branch,
                                metadata);

                            response = callResponse.Response;
                            notifResult = callResponse.result;
                        }
                        else
                            logger.LogWarning($"RId-{notif.RequestId} - EndToEndId is empty");
                    }

                    await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, response));

                    if (notifResult)
                    {
                        var tran = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                        if (tran != null)
                            tran.State = TransactionState.Verified;
                        else
                            logger.LogWarning($"RId-{notif.RequestId} - Notif Trx NotFound trxId: {notif.Id}");
                    }

                    await dc.SaveChangesAsync();

                }
            }
            catch (Exception ex)
            {
                logger.LogError(ex, $"RId-{notif.RequestId} - " + ex.Message);
            }

            logger.LogInformation($"RId-{notif.RequestId} - Res: {notifResult}.");
            return notifResult;
        }

    }
}
