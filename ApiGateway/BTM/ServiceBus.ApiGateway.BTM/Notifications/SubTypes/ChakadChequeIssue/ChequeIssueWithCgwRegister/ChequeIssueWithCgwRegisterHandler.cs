using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Models;
using BTM.ApplicationService.Temp.Business;
using ServiceBus.ApiGateway.BTM.Helpers;
using BTM.Domain.Notifications;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue.ChequeIssueWithCgwRegister
{
    public class ChequeIssueWithCgwRegisterHandler : NotificationHandler<ChequeIssueWithCgwRegisterMessage>
    {
        public ChequeIssueWithCgwRegisterHandler(INotifManager notifManager, ILogger<NotificationHandler<ChequeIssueWithCgwRegisterMessage>> logger,
         Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
            var revResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId}- Try to proccessing notif message failed with kind: Notif Id: {notif.Id}");

                using var dc = new TransactionsContext();
                var body = notif.Body.JsonDeserialize<NotifTransaction>()?.Body;
                if (!string.IsNullOrWhiteSpace(body))
                {
                    var transaction = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                    var callResponse = await NotifManager.DoChakadChequeIssueCgw(notif.RequestId, body, QueueExecutorZoneManager.Deserialize(transaction.EsbRequestZone), Options.Esb.ChakadChequeIssueCgwUrl);

                    if (!Options.Job.Notification.ChakadNotification.RetryRsCodes.Contains(callResponse.rsCode.ToString()))
                    {
                        logger.LogInformation($"RId-{notif.RequestId} - EndRetry:{callResponse.rsCode}");
                        revResult = true;
                    }
                    if (callResponse.result)
                    {
                        revResult = true;
                        transaction.State = TransactionState.Verified;
                    }
                    else if (notif.RetryCount + 1 >= Options.Job.Notification.ChakadNotification.RetryCount)
                    {
                        logger.LogInformation($"RId-{notif.RequestId} - Res: {notif.RetryCount}/{Options.Job.Notification.ChakadNotification.RetryCount}");
                        //revResult = true;
                    }
                    
                    await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, callResponse.Response));
                    await dc.SaveChangesAsync();
                }
                else
                    logger.LogWarning($"RId-{notif.RequestId} - body is empty");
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
