using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue.ChequeIssueWithCgwRegister
{
    public class ChequeIssueWithCgwRegisterListener : ListenerWithAcknowlegConfig<ChequeIssueWithCgwRegisterListener, ChequeIssueWithCgwRegisterMessage>
    {
        public ChequeIssueWithCgwRegisterListener(ILogger<ChequeIssueWithCgwRegisterListener> logger,
                  IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
              : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "ChequeIssueWithCgwRegisterListener", serviceProvider,
                    options.Queues.Notifications.MaxIncomingRequestCount,
                    options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }
    }
}
