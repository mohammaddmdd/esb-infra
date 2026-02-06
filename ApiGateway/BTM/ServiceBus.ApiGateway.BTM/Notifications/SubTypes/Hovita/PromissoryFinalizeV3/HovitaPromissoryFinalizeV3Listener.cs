using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Hovita.PromissoryFinalizeV3
{
    public class HovitaPromissoryFinalizeV3Listener : ListenerWithAcknowlegConfig<HovitaPromissoryFinalizeV3Listener, HovitaPromissoryFinalizeV3Message>
    {
        public HovitaPromissoryFinalizeV3Listener(ILogger<HovitaPromissoryFinalizeV3Listener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "HovitaPromissoryFinalizeV3Listener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }

    }
}
