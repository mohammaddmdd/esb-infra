using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PromissoryFinalizeV3
{
    public class PromissoryFinalizeBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<PromissoryFinalizeMessage>()
                                        .WithListener<PromissoryFinalizeListener, PromissoryFinalizeMessage>()
                                        .WithHandler<PromissoryFinalizeHandler, PromissoryFinalizeMessage>()
                                        .WithQueueName(ActiveMqQueueName.PromissoryFinalizeV3Notifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.PromissoryFinalizeV3);
        }
    }
}
