using System;
using Microsoft.Extensions.Logging;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.GhavaminInstallmentPayment
{
    public class GhavaminInstallmentPaymentListener : ListenerWithAcknowlegConfig<GhavaminInstallmentPaymentListener, GhavaminInstallmentPaymentMessage>
    {
        public GhavaminInstallmentPaymentListener(ILogger<GhavaminInstallmentPaymentListener> logger,
                IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "GhavaminInstallmentPaymentListener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)  { }

    }
}
