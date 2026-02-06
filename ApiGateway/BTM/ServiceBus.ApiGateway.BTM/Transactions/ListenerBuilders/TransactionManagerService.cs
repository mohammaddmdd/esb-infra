using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.Interfaces;
using Microsoft.Extensions.Options;
using ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders;
using ServiceBus.ApiGateway.BTM.Transactions.Listeners.TransactionListeners;

namespace ServiceBus.ApiGateway.BTM.Transactions.ListenerBuilders
{
    public class TransactionManagerService : ListenerBuilder<TransactionListener>
    {
        public TransactionManagerService(ILogger<TransactionManagerService> logger, IActiveMqListenToQueue listenToQueue,
                               Configs.Options options, IMessageListener<TransactionListener> messageListener)
          : base(logger,
                listenToQueue,
                messageListener,
                new ListenerConfiguration
                {
                    AcknowledgementMode = options.Queues.TransactionInfo.AcknowledgementMode,
                    ConcurrentConsumers = options.Queues.TransactionInfo.ConcurrentConsumers,
                    Destination = options.Queues.TransactionInfo.ListenQueueName,
                    ServiceName = "trx",
                    ConnectionUri = options.QueueConfiguration.ConnectionUri,
                    QueuePassWord = options.QueueConfiguration.QueuePassWord,
                    QueueUserName = options.QueueConfiguration.QueueUserName,
                    IsQueueEnable = options.QueueConfiguration.IsQueueEnable
                }) { }
    }
}

