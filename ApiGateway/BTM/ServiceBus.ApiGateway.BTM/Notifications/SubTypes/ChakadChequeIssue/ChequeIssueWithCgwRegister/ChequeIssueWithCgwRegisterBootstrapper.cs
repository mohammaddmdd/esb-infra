using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue.ChequeIssueWithCgwRegister
{
    public class ChequeIssueWithCgwRegisterBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<ChequeIssueWithCgwRegisterMessage>()
                                        .WithListener<ChequeIssueWithCgwRegisterListener, ChequeIssueWithCgwRegisterMessage>()
                                        .WithHandler<ChequeIssueWithCgwRegisterHandler, ChequeIssueWithCgwRegisterMessage>()
                                        .WithQueueName(ActiveMqQueueName.ChakadChequeIssueCgwNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.ChakadChequeIssueCgw);
        }
    }
}
