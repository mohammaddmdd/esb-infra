using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Satna
{
    public class SatnaBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<SatnaNotificationMessage>()
                                        .WithListener<SatnaNotificationsListener, SatnaNotificationMessage>()
                                        .WithHandler<SatnaNotificationHandler, SatnaNotificationMessage>()
                                        .WithQueueName(ActiveMqQueueName.SatnaNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.satna);
        }
    }
}
