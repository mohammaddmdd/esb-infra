using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PayaFromBranch
{
    public class PayaFromBranchNotificationsListener : ListenerWithAcknowlegConfig<PayaFromBranchNotificationsListener, PayaFromBranchNotificationMessage>
    {
        public PayaFromBranchNotificationsListener(ILogger<PayaFromBranchNotificationsListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "PayaFromBranchNotifListener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }

    }
}
