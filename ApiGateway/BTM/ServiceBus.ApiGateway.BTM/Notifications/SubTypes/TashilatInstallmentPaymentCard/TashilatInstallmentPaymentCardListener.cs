using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;


namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.TashilatInstallmentPaymentCard
{
    public class TashilatInstallmentPaymentCardListener : ListenerWithAcknowlegConfig<TashilatInstallmentPaymentCardListener, TashilatInstallmentPaymentCardMessage>
    {
        public TashilatInstallmentPaymentCardListener(ILogger<TashilatInstallmentPaymentCardListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "TashilatInstallmentPaymentCardListener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager) { }

    }
}
