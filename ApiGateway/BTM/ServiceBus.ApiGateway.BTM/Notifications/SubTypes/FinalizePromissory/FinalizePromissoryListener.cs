using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.FinalizePromissory
{
    public class FinalizePromissoryListener : ListenerWithAcknowlegConfig<FinalizePromissoryListener, FinalizePromissoryMessage>
    {
        public FinalizePromissoryListener(ILogger<FinalizePromissoryListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "FinalizePromissoryListener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }

    }
}
