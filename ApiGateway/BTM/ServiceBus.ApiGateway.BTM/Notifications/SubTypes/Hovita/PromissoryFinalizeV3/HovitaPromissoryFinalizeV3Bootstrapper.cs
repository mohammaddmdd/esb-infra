using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Hovita.PromissoryFinalizeV3
{
    public class HovitaPromissoryFinalizeV3Bootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<HovitaPromissoryFinalizeV3Message>()
                                        .WithListener<HovitaPromissoryFinalizeV3Listener, HovitaPromissoryFinalizeV3Message>()
                                        .WithHandler<HovitaPromissoryFinalizeV3Handler, HovitaPromissoryFinalizeV3Message>()
                                        .WithQueueName(ActiveMqQueueName.HovitaPromissoryFinalizeV3Notifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.HovitaPromissoryFinalizeV3);
        }
    }
}
