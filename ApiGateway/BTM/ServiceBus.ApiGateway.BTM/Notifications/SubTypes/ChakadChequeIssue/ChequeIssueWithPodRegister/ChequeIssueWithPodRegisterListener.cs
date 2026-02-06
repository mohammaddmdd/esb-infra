using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using System;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue.ChequeIssueWithPodRegister
{
    public class ChequeIssueWithPodRegisterListener : ListenerWithAcknowlegConfig<ChequeIssueWithPodRegisterListener, ChequeIssueWithPodRegisterMessage>
    {
        public ChequeIssueWithPodRegisterListener(ILogger<ChequeIssueWithPodRegisterListener> logger,
                  IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
              : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "ChequeIssueWithPodRegisterListener", serviceProvider,
                    options.Queues.Notifications.MaxIncomingRequestCount,
                    options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }
    }
}
