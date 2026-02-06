using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PromissoryFinalizeV3;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ReceiveInstallmentOffline
{
    public class ReceiveInstallmentOfflineBootstraper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<ReceiveInstallmentOfflineMessage>()
                                        .WithListener<ReceiveInstallmentOfflineListener, ReceiveInstallmentOfflineMessage>()
                                        .WithHandler<ReceiveInstallmentOfflineHandler, ReceiveInstallmentOfflineMessage>()
                                        .WithQueueName(ActiveMqQueueName.CoreReceiveInstallmentOfflineNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.ReceiveInstallmentOffline);
        }
    }
}
