using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.ChakadChequeIssue.ChequeIssueWithCoreRegister
{
    public class ChequeIssueWithCoreRegisterBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<ChequeIssueWithCoreRegisterMessage>()
                                        .WithListener<ChequeIssueWithCoreRegisterListener, ChequeIssueWithCoreRegisterMessage>()
                                        .WithHandler<ChequeIssueWithCoreRegisterHandler, ChequeIssueWithCoreRegisterMessage>()
                                        .WithQueueName(ActiveMqQueueName.ReChequeIssueWithCoreRegisterNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.ChakadChequeIssueWithCoreRegister);
        }
    }
}
