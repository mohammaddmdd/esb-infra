using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Ard.Listeners.ArdListeners
{
    public class ArdListener : ListenerWithAcknowlegConfig<ArdListener, ReverseArdPaymentMessage>
    {
        public ArdListener(ILogger<ArdListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Ard.SendAckBeforeProcess, "ArdListener", serviceProvider,
                  options.Queues.Ard.MaxIncomingRequestCount,
                  options.Queues.Ard.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }

    }
}
