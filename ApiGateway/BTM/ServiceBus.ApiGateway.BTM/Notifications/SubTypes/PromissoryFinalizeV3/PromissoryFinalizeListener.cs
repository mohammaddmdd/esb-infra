using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PromissoryFinalizeV3
{
    public class PromissoryFinalizeListener : ListenerWithAcknowlegConfig<PromissoryFinalizeListener, PromissoryFinalizeMessage>
    {
        public PromissoryFinalizeListener(ILogger<PromissoryFinalizeListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "PromissoryFinalizeListener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }

    }
}
