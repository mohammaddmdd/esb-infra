using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue.ChequeIssueWithPodRegister
{
    public class ChequeIssueWithPodRegisterBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<ChequeIssueWithPodRegisterMessage>()
                                        .WithListener<ChequeIssueWithPodRegisterListener, ChequeIssueWithPodRegisterMessage>()
                                        .WithHandler<ChequeIssueWithPodRegisterHandler, ChequeIssueWithPodRegisterMessage>()
                                        .WithQueueName(ActiveMqQueueName.ChakadChequeIssuePodNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.ChakadChequeIssuePod);
        }
    }
}
