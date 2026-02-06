using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using BTM.ApplicationService.Temp.Business;
using BTM.Domain.Notifications;
using Microsoft.Extensions.Logging;
using System.Threading.Tasks;
using System;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.AsyncRequest
{
    public class AsyncRequestHandler : NotificationHandler<AsyncRequestMessage>
    {
        public AsyncRequestHandler(INotifManager notifManager, ILogger<NotificationHandler<AsyncRequestMessage>> logger,
            Configs.Options options) : base(notifManager, logger, options) { }

        protected override async Task<bool> Process(Notification notif)
        {
            var notifResult = false;
            try
            {
                logger.LogInformation($"RId-{notif.RequestId} - Try to AsyncReqNotif");
                using (var dc = new TransactionsContext())
                {
                    if (!string.IsNullOrWhiteSpace(notif.Body))
                    {

                        var (result, response) = await NotifManager.DoAsyncReqNotif(notif.RequestId, notif.Body, QueueExecutorZoneManager.Deserialize((ActiveMqQueueName?)(int?)notif.RequestZone, notif.DestinationZone));
                        notifResult = result;
                        await dc.NotificationStories.AddAsync(GetNotifStoryDbModel(notif, response));

                        await dc.SaveChangesAsync();
                    }
                    else
                        logger.LogWarning($"RId-{notif.RequestId} - body is empty");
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
