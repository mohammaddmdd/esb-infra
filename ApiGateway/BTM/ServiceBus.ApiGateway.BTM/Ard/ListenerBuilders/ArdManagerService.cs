using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.ApiGateway.BTM.Ard.Listeners.ArdListeners;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;

namespace ServiceBus.ApiGateway.BTM.Ard.ListenerBuilders
{
    public class ArdManagerService : ListenerBuilder<ArdListener>
    {
        public ArdManagerService(ILogger<ArdManagerService> logger, IActiveMqListenToQueue listenToQueue,
                                 Configs.Options options, IMessageListener<ArdListener> messageListener)
            : base(logger,
                  listenToQueue,
                  messageListener,
                  new ListenerConfiguration
                  {
                      AcknowledgementMode = options.Queues.Ard.AcknowledgementMode,
                      ConcurrentConsumers = options.Queues.Ard.ConcurrentConsumers,
                      Destination = options.Queues.Ard.ListenQueueName,
                      ServiceName = "ard",
                      ConnectionUri = options.QueueConfiguration.ConnectionUri,
                      QueuePassWord = options.QueueConfiguration.QueuePassWord,
                      QueueUserName = options.QueueConfiguration.QueueUserName,
                      IsQueueEnable = options.QueueConfiguration.IsQueueEnable
                  }) { }
    }
}
