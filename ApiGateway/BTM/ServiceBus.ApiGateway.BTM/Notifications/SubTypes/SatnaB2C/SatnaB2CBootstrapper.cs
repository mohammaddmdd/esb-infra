using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.SatnaB2C
{
    public class SatnaB2CBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<SatnaB2CNotificationMessage>()
                                        .WithListener<SatnaB2CNotificationsListener, SatnaB2CNotificationMessage>()
                                        .WithHandler<SatnaB2CNotificationHandler, SatnaB2CNotificationMessage>()
                                        .WithQueueName(ActiveMqQueueName.SatnaB2CNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.satnaB2C);
        }
    }
}
