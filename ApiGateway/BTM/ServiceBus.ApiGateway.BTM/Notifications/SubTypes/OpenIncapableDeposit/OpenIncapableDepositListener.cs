using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.OpenIncapableDeposit
{
    public class OpenIncapableDepositListener : ListenerWithAcknowlegConfig<OpenIncapableDepositListener, OpenIncapableDepositMessage>
    {
        public OpenIncapableDepositListener(ILogger<OpenIncapableDepositListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
          : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "OpenIncapableDepositListener", serviceProvider,
                options.Queues.Notifications.MaxIncomingRequestCount, options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        {
        }
    }
}
