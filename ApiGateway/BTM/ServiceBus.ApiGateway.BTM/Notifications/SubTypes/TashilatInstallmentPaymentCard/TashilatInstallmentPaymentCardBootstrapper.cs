using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.TashilatInstallmentPaymentCard
{
    public class TashilatInstallmentPaymentCardBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<TashilatInstallmentPaymentCardMessage>()
                                        .WithListener<TashilatInstallmentPaymentCardListener, TashilatInstallmentPaymentCardMessage>()
                                        .WithHandler<TashilatInstallmentPaymentCardHandler, TashilatInstallmentPaymentCardMessage>()
                                        .WithQueueName(ActiveMqQueueName.TashilatInstallmentPaymentCardNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.TashilatInstallmentPaymentCard);
        }
    }
}
