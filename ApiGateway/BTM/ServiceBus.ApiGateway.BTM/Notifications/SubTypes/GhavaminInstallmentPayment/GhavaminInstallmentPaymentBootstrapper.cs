using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.GhavaminInstallmentPayment
{
    public class GhavaminInstallmentPaymentBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<GhavaminInstallmentPaymentMessage>()
                                        .WithListener<GhavaminInstallmentPaymentListener, GhavaminInstallmentPaymentMessage>()
                                        .WithHandler<GhavaminInstallmentPaymentnHandler, GhavaminInstallmentPaymentMessage>()
                                        .WithQueueName(ActiveMqQueueName.GhavaminInstallmentPaymentNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.GhavaminInstallmentPayment);
        }
    }

}
