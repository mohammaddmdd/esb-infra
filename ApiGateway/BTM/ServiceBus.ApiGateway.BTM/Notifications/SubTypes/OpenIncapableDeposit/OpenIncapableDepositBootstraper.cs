using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.OpenIncapableDeposit
{
    public class OpenIncapableDepositBootstraper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<OpenIncapableDepositMessage>()
                                        .WithListener<OpenIncapableDepositListener, OpenIncapableDepositMessage>()
                                        .WithHandler<OpenIncapableDepositHandler, OpenIncapableDepositMessage>()
                                        .WithQueueName(ActiveMqQueueName.OpenIncapableDepositNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.OpenIncapableDeposit);
        }
    }
}
