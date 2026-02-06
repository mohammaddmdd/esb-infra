using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue
{
    public class ChakadChequeIssueBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<ChakadChequeIssueMessage>()
                                        .WithListener<ChakadChequeIssueListener, ChakadChequeIssueMessage>()
                                        .WithHandler<ChakadChequeIssueHandler, ChakadChequeIssueMessage>()
                                        .WithQueueName(ActiveMqQueueName.ChakadChequeIssueNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.ChakadChequeIssue);
        }
    }
}
