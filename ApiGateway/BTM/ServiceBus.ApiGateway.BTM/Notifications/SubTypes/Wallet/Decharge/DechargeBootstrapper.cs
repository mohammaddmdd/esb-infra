using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Wallet.Decharge
{
    public class DechargeBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<DechargeMessage>()
                                        .WithListener<DechargeListener, DechargeMessage>()
                                        .WithHandler<DechargeHandler, DechargeMessage>()
                                        .WithQueueName(ActiveMqQueueName.DechargeWalletNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.DechargeWallet);
        }
    }
}
