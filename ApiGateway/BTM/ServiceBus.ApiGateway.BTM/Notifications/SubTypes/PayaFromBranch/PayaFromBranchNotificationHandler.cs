using BTM.ApplicationService.Temp.Business;
using BTM.Domain.Notifications;
using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PayaFromBranch
{
    public class PayaFromBranchNotificationHandler : NotificationHandler<PayaFromBranchNotificationMessage>
    {
        public PayaFromBranchNotificationHandler(
            INotifManager notifManager,
            ILogger<NotificationHandler<PayaFromBranchNotificationMessage>> logger,
            Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var notifResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId} - Try to PayaFromBranchNotif");
                using (var dc = new TransactionsContext())
                {
                    var payaTransaction = dc.PayaTransactions.FirstOrDefault(w => w.TransactionId == notif.Id && w.IsSuccess && w.TransactionType == TransactionKind.PayaFromBranch);

                    logger.LogInformation($"RId-{notif.RequestId} - PayaFromBranchNotif");

                    var callResponse = await NotifManager.DoPayaSendNotifAch(notif.RequestId, notif.Id);

                    var response = callResponse.Response;
                    notifResult = callResponse.result;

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
