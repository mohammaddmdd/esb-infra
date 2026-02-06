using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler.DynamicListeners
{
    public class DynamicListener : ListenerWithAcknowlegConfig<DynamicListener, DynamicMessage>
    {
        public DynamicListener(ILogger<DynamicListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.TransactionInfo.SendAckBeforeProcess, "DynamicListener", serviceProvider,
                  options.Queues.TransactionInfo.MaxIncomingRequestCount,
                  options.Queues.TransactionInfo.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }

    }

}
