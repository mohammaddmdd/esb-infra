using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.Wallet.Transfer
{
    public class TransferWalletBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<TransferWalletMessage>()
                                        .WithListener<TransferWalletListener, TransferWalletMessage>()
                                        .WithHandler<TransferWalletHandler, TransferWalletMessage>()
                                        .WithQueueName(ActiveMqQueueName.TransferWalletNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.TransferWallet);
        }
    }
}
