using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.Interfaces;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;
using ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.GeneralReverseListeners;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.ListenerBuilders
{
    public class GeneralReverseManagerService : ListenerBuilder<GeneralReverseListener>
    {
        public GeneralReverseManagerService(ILogger<GeneralReverseManagerService> logger, IActiveMqListenToQueue listenToQueue,
                                Configs.Options options, IMessageListener<GeneralReverseListener> messageListener)
           : base(logger,
                 listenToQueue,
                 messageListener,
                 new ListenerConfiguration
                 {
                     AcknowledgementMode = options.Queues.ReverseTransaction.AcknowledgementMode,
                     ConcurrentConsumers = options.Queues.ReverseTransaction.ConcurrentConsumers,
                     Destination = options.Queues.ReverseTransaction.ListenQueueName,
                     ServiceName = "rvs",
                     ConnectionUri = options.QueueConfiguration.ConnectionUri,
                     QueuePassWord = options.QueueConfiguration.QueuePassWord,
                     QueueUserName = options.QueueConfiguration.QueueUserName,
                     IsQueueEnable = options.QueueConfiguration.IsQueueEnable
                 })
        { }
    }
}
