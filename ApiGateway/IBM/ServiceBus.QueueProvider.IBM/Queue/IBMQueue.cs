using ServiceBus.QueueProvider.Contract;
using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.IBM.Queue.Producer;
using ServiceBus.QueueProvider.IBM.Queue.Consumer.ConcurrentConsumer;
using ServiceBus.QueueProvider.IBM.ConnectionHandler;
using ServiceBus.QueueProvider.Contract.IBM;

namespace ServiceBus.QueueProvider.IBM.Queue
{
    internal class IBMQueue : IDisposable
    {
        #region properties & constructors
        private readonly ILogger _logger;
        private readonly string _queuename;
        private readonly IBMConnectionConfig _connectionConfig;
        private readonly object _producerCreationLock = new();
        private readonly object _consumerCreationLock = new();
        
        public readonly bool IsQueueCreated = false;
        //sensitive resources
        private IBMProducer _ibmProducer;
        private IBMConcurrentConsumerTemplateMethod _concurrentConsumers;

        internal IBMQueue(IBMConnectionConfig connectionConfig, string queuename, ILogger logger)
        {
            _queuename = queuename;
            _connectionConfig = connectionConfig;
            _logger = logger;
            IsQueueCreated = new IBMQueueFactory().CreateQueue(_logger, queuename, _connectionConfig);
        }

        #endregion

        internal bool CreateProducer(IBMConnectionHandler connectionHandler, IBMProducerConfig producerConfig)
        {
            if (!IsQueueCreated) return false;

            if (_ibmProducer != null) return true;

            bool isProducerCreated = false;
            lock (_producerCreationLock)
            {
                if (_ibmProducer != null) return true;
                
                var tmpProducer = new IBMProducer();
                if (tmpProducer.CreateProducer(connectionHandler, producerConfig, _logger))
                {
                    _ibmProducer = tmpProducer;
                    isProducerCreated = true;
                }
            }

            return isProducerCreated;
        }

        internal bool CreateConcurrentConsumer(IBMConfig ibmConfig, Action<object> onMessage)
        {
            if (!IsQueueCreated) return false;

            if (_concurrentConsumers!= null) return _concurrentConsumers.ReadyToUse;

            lock (_consumerCreationLock)
            {
                if (_concurrentConsumers != null) return _concurrentConsumers.ReadyToUse;

                _concurrentConsumers = new IBMConcurrentConsumer(_logger, ibmConfig, _connectionConfig, onMessage);
            }
            return _concurrentConsumers.ReadyToUse;
        }

        internal List<(string nameWithIndex, IQueueConsumer consumer)> CreateBatchConcurrentConsumer(IBMConfig ibmConfig)
        {
            if (!IsQueueCreated) return null;

            if (_concurrentConsumers != null) return GetConsumersWithNames();

            IBMConcurrentBatchConsumer batchConsumer = null;
            lock (_consumerCreationLock)
            {
                if (_concurrentConsumers != null) return GetConsumersWithNames();

                batchConsumer = new IBMConcurrentBatchConsumer(_logger, ibmConfig, _connectionConfig);
                _concurrentConsumers = batchConsumer;
            }
            
            if(!_concurrentConsumers.ReadyToUse) return null;

            return batchConsumer.GetConsumersWithName();
        }

        internal bool Send(IBMReplyMessage replyModel)
        {
            return _ibmProducer.Send(replyModel);
        }

        public void Dispose()
        {
            try
            {
                _ibmProducer?.Dispose();
                _concurrentConsumers?.Dispose();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"error disposing IBMQueue. msg:{ex.Message}");
            }
        }

        #region private methods

        private List<(string nameWithIndex, IQueueConsumer consumer)> GetConsumersWithNames()
        {
            if (_concurrentConsumers.ReadyToUse)
                return ((IBMConcurrentBatchConsumer)_concurrentConsumers).GetConsumersWithName();

            return null;
        }

        #endregion
    }
}
