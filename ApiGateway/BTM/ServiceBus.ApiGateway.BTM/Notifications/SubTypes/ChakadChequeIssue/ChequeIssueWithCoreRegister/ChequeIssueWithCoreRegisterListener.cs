using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue.ChequeIssueWithCoreRegister
{
    public class ChequeIssueWithCoreRegisterListener : ListenerWithAcknowlegConfig<ChequeIssueWithCoreRegisterListener, ChequeIssueWithCoreRegisterMessage>
    {
        public ChequeIssueWithCoreRegisterListener(ILogger<ChequeIssueWithCoreRegisterListener> logger,
                  IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
              : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "ChequeIssueWithCoreRegisterListener", serviceProvider,
                    options.Queues.Notifications.MaxIncomingRequestCount,
                    options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }
    }
}
