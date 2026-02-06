using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using System;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadActivation
{
    public class ChakadActivationListener : ListenerWithAcknowlegConfig<ChakadActivationListener, ChakadActivationMessage>
    {
        public ChakadActivationListener(ILogger<ChakadActivationListener> logger,
                  IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
              : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "ChakadActivationListener", serviceProvider,
                    options.Queues.Notifications.MaxIncomingRequestCount,
                    options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }
    }
}
