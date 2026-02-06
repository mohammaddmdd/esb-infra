using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Wallet.Purchase
{
    public class PurchaseListener : ListenerWithAcknowlegConfig<PurchaseListener, PurchaseMessage>
    {
        public PurchaseListener(ILogger<PurchaseListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "PurchaseListener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }
    }
}
