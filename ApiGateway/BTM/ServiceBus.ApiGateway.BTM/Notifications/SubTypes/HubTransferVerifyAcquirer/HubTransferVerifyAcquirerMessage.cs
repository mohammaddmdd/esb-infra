using ServiceBus.ApiGateway.BTM.Notifications.NotificationBases;
using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.HubTransferVerifyAcquirer
{    
    public class HubTransferVerifyAcquirerBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<HubTransferVerifyAcquirerMessage>()
                                        .WithListener<HubTransferVerifyAcquirerListener, HubTransferVerifyAcquirerMessage>()
                                        .WithHandler<HubTransferVerifyAcquirerHandler, HubTransferVerifyAcquirerMessage>()
                                        .WithQueueName(ActiveMqQueueName.HubTransferVerifyAcquirerNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.HubTransferVerifyAcquirer);
        }
    }
}
