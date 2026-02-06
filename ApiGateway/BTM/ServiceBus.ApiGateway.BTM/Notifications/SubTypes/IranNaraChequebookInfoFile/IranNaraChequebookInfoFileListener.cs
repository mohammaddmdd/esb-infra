using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.Listeners;
using ServiceBus.ApiGateway.Infra.NodeControlUnit;

namespace ServiceBus.ApiGateway.BTM.Notifications.SubTypes.IranNaraChequebookInfoFile
{
    public class IranNaraChequebookInfoFileListener : ListenerWithAcknowlegConfig<IranNaraChequebookInfoFileListener, IranNaraChequebookInfoFileMessage>
    {
        public IranNaraChequebookInfoFileListener(ILogger<IranNaraChequebookInfoFileListener> logger, IServiceProvider serviceProvider, Configs.Options options, NodeControlManager nodeControlManager)
            : base(logger, options.Queues.Notifications.SendAckBeforeProcess, "IranNaraChequebookInfoFileListener", serviceProvider,
                  options.Queues.Notifications.MaxIncomingRequestCount,
                  options.Queues.Notifications.MaxIncomingRequestCheckingInterval, nodeControlManager)
        { }

    }
}
