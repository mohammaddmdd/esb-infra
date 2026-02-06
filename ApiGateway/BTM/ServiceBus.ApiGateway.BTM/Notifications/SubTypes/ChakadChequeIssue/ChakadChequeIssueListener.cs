using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using System;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue
{
    public class ChakadChequeIssueListener : ListenerWithAcknowlegConfig<ChakadChequeIssueListener, ChakadChequeIssueMessage>
    {
        public ChakadChequeIssueListener(ILogger<ChakadChequeIssueListener> logger,
                  IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
              : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "ChakadChequeIssueListener", serviceProvider,
                    options.Queues.Notifications.MaxIncomingRequestCount,
                    options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }
    }
}
