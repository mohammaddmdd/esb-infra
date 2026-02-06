using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ReceiveInstallmentOffline
{
    public class ReceiveInstallmentOfflineListener : ListenerWithAcknowlegConfig<ReceiveInstallmentOfflineListener, ReceiveInstallmentOfflineMessage>
    {
        public ReceiveInstallmentOfflineListener(ILogger<ReceiveInstallmentOfflineListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
          : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "ReceiveInstallmentOfflineListener", serviceProvider,
                 options.Queues.Notifications.MaxIncomingRequestCount,
                 options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }


    }
}
