using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.Interfaces;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;
using ServiceBus.ApiGateway.BTM.ReverseJobInfoes.Listeners.ReverseJobListeners;

namespace ServiceBus.ApiGateway.BTM.ReverseJobInfoes.ListenerBuilders
{
    public class ReverseJobManagerService : ListenerBuilder<ReverseJobListener>
    {
        public ReverseJobManagerService(ILogger<ReverseJobManagerService> logger, IActiveMqListenToQueue listenToQueue,
                              Configs.Options options, IMessageListener<ReverseJobListener> messageListener)
            : base(logger,
                  listenToQueue,
                  messageListener,
                  new ListenerConfiguration
                  {
                      AcknowledgementMode = options.Queues.ReverseJobs.AcknowledgementMode,
                      ConcurrentConsumers = options.Queues.ReverseJobs.ConcurrentConsumers,
                      Destination = options.Queues.ReverseJobs.ListenQueueName,
                      ServiceName = "reverseJob",
                      ConnectionUri = options.QueueConfiguration.ConnectionUri,
                      QueuePassWord = options.QueueConfiguration.QueuePassWord,
                      QueueUserName = options.QueueConfiguration.QueueUserName,
                      IsQueueEnable = options.QueueConfiguration.IsQueueEnable
                  }) { }
    }
}
