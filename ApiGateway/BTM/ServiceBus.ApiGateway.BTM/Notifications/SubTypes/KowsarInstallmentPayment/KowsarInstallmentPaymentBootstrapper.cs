using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.KowsarInstallmentPayment
{
    public class KowsarInstallmentPaymentBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<KowsarInstallmentPaymentMessage>()
                                        .WithListener<KowsarInstallmentPaymentListener, KowsarInstallmentPaymentMessage>()
                                        .WithHandler<KowsarInstallmentPaymentHandler, KowsarInstallmentPaymentMessage>()
                                        .WithQueueName(ActiveMqQueueName.KowsarInstallmentPaymentNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.KowsarInstallmentPayment);
        }
    }
}
