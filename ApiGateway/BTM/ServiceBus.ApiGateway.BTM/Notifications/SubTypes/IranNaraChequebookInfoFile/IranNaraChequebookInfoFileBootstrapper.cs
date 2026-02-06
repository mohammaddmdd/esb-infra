using Microsoft.Extensions.DependencyInjection;
using ServiceBus.ApiGateway.BTM.Notifications.Builders;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.IranNaraChequebookInfoFile
{
    public class IranNaraChequebookInfoFileBootstrapper
    {
        public static void Wireup(IServiceCollection services, Jobs.INotificationTypeMapper mapper, SubNotificationContainer container)
        {
            SubTypeNotificationBuilder.Builder(services, mapper, container)
                                        .WithNotificationMessage<IranNaraChequebookInfoFileMessage>()
                                        .WithListener<IranNaraChequebookInfoFileListener, IranNaraChequebookInfoFileMessage>()
                                        .WithHandler<IranNaraChequebookInfoFileHandler, IranNaraChequebookInfoFileMessage>()
                                        .WithQueueName(ActiveMqQueueName.IranNaraChequebookInfoFileNotifications)
                                        .CreateExecuterZone()
                                        .CreateQueue()
                                        .Build(NotificationKind.IranNaraChequebookInfoFile);
        }
    }
}
