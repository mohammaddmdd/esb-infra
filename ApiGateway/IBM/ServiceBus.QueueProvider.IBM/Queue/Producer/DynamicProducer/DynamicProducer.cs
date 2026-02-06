using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.IBM.ConnectionHandler;
using ServiceBus.QueueProvider.Contract.IBM;
using IBM.XMS;

namespace ServiceBus.QueueProvider.IBM.Queue.Producer.DynamicProducer
{
    internal class DynamicProducer : IDisposable
    {
        #region properties & constructors
        private readonly ILogger<DynamicProducer> _logger;
        private readonly IBMConnectionConfig _connectionConfig;

        //sensitive resources
        private readonly IBMConnectionHandler _connectionHandler;
        private IBMProducer _producer;

        internal DynamicProducer(ILogger<DynamicProducer> logger, IBMConnectionConfig connectionConfig)
        {
            _logger = logger;
            _connectionConfig = connectionConfig;
            _connectionHandler = new IBMConnectionHandler(_connectionConfig, logger);
        }
        #endregion

        internal bool TryToCreate(IBMProducerConfig producerConfig)
        {
            try
            {
                var connection = _connectionHandler.GetOrCreateConnection();

                if (connection == null)
                {
                    _logger.LogError($"can not creat producer wih name : {producerConfig.QueueName}. connection is broken");
                    return false;
                }

                if (!new IBMQueueFactory().CreateQueue(_logger, producerConfig.QueueName, _connectionConfig))
                {
                    _logger.LogError($"can not creat Q wih name : {producerConfig.QueueName}");
                    return false;
                }

                _producer = new IBMProducer();
                if (!_producer.CreateProducer(_connectionHandler, producerConfig, _logger))
                {
                    _logger.LogError($"can not creat producer Q : {producerConfig.QueueName}");
                    return false;
                }

                _connectionHandler.TryToStartConnection();
                return _connectionHandler.ConnectionStarted();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"failed to create dynamic producer : {producerConfig.QueueName}. msg : {ex.Message}");
                return false;
            }
        }

        internal void Send(IBMReplyMessage replyModel)
        {
            _producer.Send(replyModel);
        }

        public void Dispose()
        {
            try
            {
                _producer?.Dispose();
                _connectionHandler?.Dispose();
            }
            catch (XMSException ex)
            {
                _logger.LogError(ex, $"error disposing ibm DynamicProducer. msg:{ex.Message}. Eextracted exception : {ex.ToString()}");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"error disposing ibm DynamicProducer. msg:{ex.Message}");
            }
        }

    }
}
