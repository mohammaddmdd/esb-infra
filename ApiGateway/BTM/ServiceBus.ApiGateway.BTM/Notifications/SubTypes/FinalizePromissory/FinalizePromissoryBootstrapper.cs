using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.FinalizePromissory
{
    public class FinalizePromissoryBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<FinalizePromissoryMessage>()
                                        .WithListener<FinalizePromissoryListener, FinalizePromissoryMessage>()
                                        .WithHandler<FinalizePromissoryHandler, FinalizePromissoryMessage>()
                                        .WithQueueName(ActiveMqQueueName.FinalizePromissoryNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.FinalizePromissory);
        }
    }
}
