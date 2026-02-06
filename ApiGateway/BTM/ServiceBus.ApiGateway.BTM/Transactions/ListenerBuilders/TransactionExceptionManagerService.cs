using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ServiceBus.QueueProvider.Interfaces;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;
using ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionExceptioListeners;

namespace ServiceBus.ApiGateway.BTM.Transactions.ListenerBuilders
{
    public class TransactionExceptionManagerService : ListenerBuilder<TransactionExListener>
    {
        public TransactionExceptionManagerService(ILogger<TransactionExceptionManagerService> logger, IActiveMqListenToQueue listenToQueue,
                                 Configs.Options options, IMessageListener<TransactionExListener> messageListener)
            : base(logger,
                  listenToQueue,
                  messageListener,
                  new ListenerConfiguration
                  {
                      AcknowledgementMode = options.Queues.TransactionExceptionInfo.AcknowledgementMode,
                      ConcurrentConsumers = options.Queues.TransactionExceptionInfo.ConcurrentConsumers,
                      Destination = options.Queues.TransactionExceptionInfo.ListenQueueName,
                      ServiceName = "trxEx",
                      ConnectionUri = options.QueueConfiguration.ConnectionUri,
                      QueuePassWord = options.QueueConfiguration.QueuePassWord,
                      QueueUserName = options.QueueConfiguration.QueueUserName,
                      IsQueueEnable = options.QueueConfiguration.IsQueueEnable
                  }) { }
    }
}
