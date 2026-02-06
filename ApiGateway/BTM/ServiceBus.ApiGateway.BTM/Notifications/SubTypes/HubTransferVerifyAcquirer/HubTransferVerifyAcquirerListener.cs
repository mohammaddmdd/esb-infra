using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.HubTransferVerifyAcquirer
{
    public class HubTransferVerifyAcquirerListener : ListenerWithAcknowlegConfig<HubTransferVerifyAcquirerListener, HubTransferVerifyAcquirerMessage>
    {
        public HubTransferVerifyAcquirerListener(ILogger<HubTransferVerifyAcquirerListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "HubTransferVerifyAcquirerListener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }

    }
}
