using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using BTM.ApplicationService.Temp.Business;
using BTM.Domain.Notifications;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;
using System.Linq;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;
using ServiceBus.ApiGateway.BTM.Helpers;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadActivation
{
    public class ChakadActivationHandler : NotificationHandler<ChakadActivationMessage>
    {
        public ChakadActivationHandler(INotifManager notifManager, ILogger<NotificationHandler<ChakadActivationMessage>> logger,
            Configs.Options options) : base(notifManager, logger, options)
        { }

        protected override async Task<bool> Process(Notification notif)
        {
           var revResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId}- Try to ChakadActivation Notif Id: {notif.Id}");
               
                using var dc = new TransactionsContext();
                var body = notif.Body.JsonDeserialize<NotifTransaction>()?.Body;
                if (!string.IsNullOrWhiteSpace(body))
                {
                    var transaction = dc.Transactions.FirstOrDefault(w => w.TransactionId == notif.Id);
                    var callResponse = await NotifManager.DoChakadActivation(notif.RequestId, body, QueueExecutorZoneManager.Deserialize(transaction.EsbRequestZone), Options.Esb.ChakadActivationUrl);

                    if (!Options.Job.Notification.ChakadNotification.RetryRsCodes.Contains(callResponse.rsCode.ToString()))
                    {
                        logger.LogInformation($"RId-{notif.RequestId} - EndRetry:{callResponse.rsCode}");
                        revResult = true;
                    }
                    else if (notif.RetryCount + 1 >= Options.Job.Notification.ChakadNotification.RetryCount)
                    {
                        logger.LogInformation($"RId-{notif.RequestId} - Res: {notif.RetryCount}/{Options.Job.Notification.ChakadNotification.RetryCount}");
                        revResult = true;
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
