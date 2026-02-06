using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Paya
{
    public class PayaBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<PayaNotificationMessage>()
                                        .WithListener<PayaNotificationsListener, PayaNotificationMessage>()
                                        .WithHandler<PayaNotificationHandler, PayaNotificationMessage>()
                                        .WithQueueName(ActiveMqQueueName.PayaNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.Paya);
        }
    }
}
