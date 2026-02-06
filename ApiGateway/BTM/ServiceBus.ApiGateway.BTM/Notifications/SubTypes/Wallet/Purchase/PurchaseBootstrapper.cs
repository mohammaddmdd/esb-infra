using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Wallet.Purchase
{
    public class PurchaseBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<PurchaseMessage>()
                                        .WithListener<PurchaseListener, PurchaseMessage>()
                                        .WithHandler<PurchaseHandler, PurchaseMessage>()
                                        .WithQueueName(ActiveMqQueueName.PurchaseWalletNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.PurchaseWallet);
        }
    }
}
