//using System;
//using Microsoft.Extensions.Logging;
//using Microsoft.Extensions.Options;
//using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;

//namespace ServiceBus.ApiGateway.BTM.Notifications.NotificationBases
//{
//    public class NotificationsListener : ListenerWithAcknowlegConfig<NotificationsListener, SendNotificationMessage>
//    {
//        public NotificationsListener(ILogger<NotificationsListener> logger, IServiceProvider serviceProvider, IOptions<Configs.Options> options)
//            : base(logger, options.Value.Queues.Notifications.SendAckBeforeProcess, "NotifListener", serviceProvider,
//                  options.Value.Queues.Notifications.MaxIncomingRequestCount,
//                  options.Value.Queues.Notifications.MaxIncomingRequestCheckingInterval) { }

//    }
//}
