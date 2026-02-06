using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PaymentAndIssueThirdPartyInsurance
{
    public class PaymentAndIssueThirdPartyInsuranceListener : ListenerWithAcknowlegConfig<PaymentAndIssueThirdPartyInsuranceListener, PaymentAndIssueThirdPartyInsuranceMessage>
    {
        public PaymentAndIssueThirdPartyInsuranceListener(ILogger<PaymentAndIssueThirdPartyInsuranceListener> logger, IServiceProvider serviceProvider,
            Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "PaymentAndIssueThirdPartyInsuranceListener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager) { }

    }
}
