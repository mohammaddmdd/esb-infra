using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Satna
{
    public class SatnaNotificationsListener : ListenerWithAcknowlegConfig<SatnaNotificationsListener, SatnaNotificationMessage>
    {
        public SatnaNotificationsListener(ILogger<SatnaNotificationsListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "SatnaNotifListener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager) { }

    }
}
