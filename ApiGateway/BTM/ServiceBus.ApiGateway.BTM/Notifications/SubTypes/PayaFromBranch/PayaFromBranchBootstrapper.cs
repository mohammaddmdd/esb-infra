using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PayaFromBranch
{
    public class PayaFromBranchBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<PayaFromBranchNotificationMessage>()
                                        .WithListener<PayaFromBranchNotificationsListener, PayaFromBranchNotificationMessage>()
                                        .WithHandler<PayaFromBranchNotificationHandler, PayaFromBranchNotificationMessage>()
                                        .WithQueueName(ActiveMqQueueName.PayaFromBranchNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.PayaFromBranch);
        }
    }
}
