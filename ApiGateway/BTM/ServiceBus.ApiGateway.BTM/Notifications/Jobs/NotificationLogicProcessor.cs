using System;
using System.Linq;
using System.Threading.Tasks;
using BTM.Domain.Notifications;
using Microsoft.Extensions.Logging;
using Serilog.Context;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler;
using ServiceBus.ApiGateway.BTM.Helpers;
using ServiceBus.ApiGateway.BTM.MultiNodeActivators;
using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using ServiceBus.ApiGateway.BTM.Persistense.EF._1_Contexts;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.BTM.Notifications.Jobs
{
    public class NotificationLogicProcessor : ServiceLogicProcessorWithHeartBeatTemplateMethod<NotificationOptions, NotificationLogicProcessor>
    {
        private readonly INotificationTypeQueueFinder _queueFinder;

        public NotificationLogicProcessor(ILogger<NotificationLogicProcessor> logger,
            TransactionsContext dbContext, NodeActiveRetainer nodeActiveRetainer, IActiveMqHandler activeMqHandler,
            INotificationTypeQueueFinder queueFinder)
            : base(dbContext, nodeActiveRetainer, logger, activeMqHandler)
        {
            _queueFinder = queueFinder;
        }

        public async override Task Process(object state)
        {
            using (LogContext.PushProperty("JobId", $"NotifyActivatorJob"))
                Logger.LogDebug("NotifySrv DoAct func started");
            var dateTimeNow = DateTime.Now;
            try
            {
                var notifJobs = DataContext.Notifications
                    .Where(a => a.RetryCount < _serviceOptions.MaxTryCount)
                    .Where(a => a.ActivationDateTime == null || a.ActivationDateTime <= dateTimeNow)
                    .Where(a => a.ExpirationMessageDateTime == null || a.ExpirationMessageDateTime < dateTimeNow)
                    .OrderBy(o => o.RetryCount).ThenBy(o => o.InsertDate)
                    .Take(_serviceOptions.MaxNotifPerRunningJob)
                    .ToList();
				
				Logger.LogDebug($"notif count :{notifJobs.Count}");

                foreach (var notifJobInfo in notifJobs)
                {
                    using (LogContext.PushProperty("JobId", $"{notifJobInfo.RequestId}_NotifyActivator"))
                    {
                        var expirationInMilliseconds = _serviceOptions.IntervalCoefficient * _serviceOptions.Interval;
                        var message = BuildMessage(notifJobInfo, expirationInMilliseconds);
                    
                        var currentItem = DataContext.Notifications.FirstOrDefault(a => a.Id == notifJobInfo.Id && a.NotifKind == notifJobInfo.NotifKind);
                        if (currentItem != null)
							currentItem.ExpirationMessageDateTime = DateTime.Now.AddMilliseconds(expirationInMilliseconds).AddSeconds(_serviceOptions.DatabaseAdditionalDelayTime);

                        await DataContext.SaveChangesAsync();

                        if (!ActiveMqHandler.SendToQueue(message).Result)
                        {
                            Logger.LogError("SomeThing went wrong in sending message - notificationQueue", $"RId- {notifJobInfo.RequestId} - trxId :{notifJobInfo.Id}");
                            return;
                        }

                        Logger.LogDebug($"notif with reqId :{notifJobInfo.RequestId} sent to queue - trxId :{notifJobInfo.Id}, NotifKind: {QueueExecutorZoneManager.Get(_queueFinder.GetQueueName(notifJobInfo.NotifKind)).QueueName}");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, ex.Message);
            }
            Logger.LogDebug("NotifySrv DoAct finished.");
        }

        private SmallQueueMessage BuildMessage(Notification notifJobInfo, int expiration)
        {
            var ttl = TimeSpan.FromMilliseconds(expiration);
            return new SmallQueueMessage
            {
                RequestId = notifJobInfo.RequestId,
                MessageBody = new SendNotificationMessage() { RequestId = notifJobInfo.RequestId }.ToSafeJson(),
                QueueName = QueueExecutorZoneManager.Get(_queueFinder.GetQueueName(notifJobInfo.NotifKind)).QueueName,
                TimeToLive = ttl,
                TimeOut = ttl
            };
        }
    }
}
