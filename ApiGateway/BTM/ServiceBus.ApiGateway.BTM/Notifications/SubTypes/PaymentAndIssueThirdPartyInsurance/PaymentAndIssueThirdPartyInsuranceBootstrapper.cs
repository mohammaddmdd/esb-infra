using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.PaymentAndIssueThirdPartyInsurance
{
    public class PaymentAndIssueThirdPartyInsuranceBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<PaymentAndIssueThirdPartyInsuranceMessage>()
                                        .WithListener<PaymentAndIssueThirdPartyInsuranceListener, PaymentAndIssueThirdPartyInsuranceMessage>()
                                        .WithHandler<PaymentAndIssueThirdPartyInsuranceHandler, PaymentAndIssueThirdPartyInsuranceMessage>()
                                        .WithQueueName(ActiveMqQueueName.PaymentAndIssueThirdPartyInsuranceNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.PaymentAndIssueThirdPartyInsurance);
        }
    }

}
