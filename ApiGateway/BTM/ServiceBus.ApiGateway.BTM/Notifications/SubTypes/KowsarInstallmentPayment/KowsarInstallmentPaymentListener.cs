using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.KowsarInstallmentPayment
{
    public class KowsarInstallmentPaymentListener : ListenerWithAcknowlegConfig<KowsarInstallmentPaymentListener, KowsarInstallmentPaymentMessage>
    {
        public KowsarInstallmentPaymentListener(ILogger<KowsarInstallmentPaymentListener> logger, IServiceProvider serviceProvider,
            Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "KowsarInstallmentPaymentListener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }

    }
}
