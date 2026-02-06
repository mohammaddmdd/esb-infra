using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.SatnaB2C
{
    public class SatnaB2CNotificationsListener : ListenerWithAcknowlegConfig<SatnaB2CNotificationsListener, SatnaB2CNotificationMessage>
    {
        public SatnaB2CNotificationsListener(ILogger<SatnaB2CNotificationsListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "SatnaB2CNotifListener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager) { }

    }
}
