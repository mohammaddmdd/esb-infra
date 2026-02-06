using ServiceBus.QueueProvider.Contract;
using IBM.XMS;
using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using ServiceBus.QueueProvider.IBM.ConnectionHandler;
using ServiceBus.QueueProvider.IBM.Queue;
using ServiceBus.QueueProvider.IBM.Queue.Producer;
using ServiceBus.QueueProvider.IBM.Queue.Producer.DynamicProducer;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using ServiceBus.ApiGateway.Core.Business.Options;
using ServiceBus.QueueProvider.Contract.IBM;

namespace ServiceBus.QueueProvider.IBMImpl
{
    public class IBMMessagingSterategy : IIBMMessagingSterategy
    {
        #region properties & constructors
        private readonly ILogger<IBMMessagingSterategy> _logger;
        private readonly IBMConnectionConfig _connectionConfig;
        private IBMProducerConfig _producerConfig;
        private readonly object _createQueueObject = new();

        //sensitive resources
        private readonly IBMConnectionHandler _producerConnectionHandler;
        private readonly IBMDynamicProducerHandler _producerDynamicHandler;
        private readonly ConcurrentDictionary<string, IBMQueue> _queues = new();

        public IBMMessagingSterategy(ILogger<IBMMessagingSterategy> logger, IBMConnectionConfig config, IBMDynamicProducerHandler producerDynamicHandler)
        {
            _logger = logger;
            _connectionConfig = config;
            _producerConnectionHandler = new IBMConnectionHandler(config, _logger);
            _producerDynamicHandler = producerDynamicHandler;
        }
        #endregion

        public bool CreateProducer(IQueueConfig config)
        {
            var ibmConfig = (IBMConfig)config;

            if (_producerConnectionHandler.ConnectionStarted())
            {
                _logger.LogWarning($"Q:{ibmConfig.QueueName} : producer can not be added to a started or disposed connection.");
                return false;
            }
            
            _producerConfig = new IBMProducerConfig { AcknowledgeMode = (AcknowledgeMode)ibmConfig.AckMode, QueueName = ibmConfig.QueueName};
            var queue = GetOrCreateQueue(ibmConfig.QueueName);
            
            if (!queue.IsQueueCreated) return false;

            return queue.CreateProducer(
                _producerConnectionHandler,
                new IBMProducerConfig { QueueName = ibmConfig.QueueName, AcknowledgeMode = (AcknowledgeMode)ibmConfig.AckMode});
		}

        public bool CreateConsumer(IQueueConfig config, Action<object> OnMessage)
        {
            var ibmConfig = (IBMConfig)config;
            var queue = GetOrCreateQueue(ibmConfig.QueueName);
            if (!queue.IsQueueCreated) return false;

            return queue.CreateConcurrentConsumer(ibmConfig, OnMessage);
        }

        public List<(string nameWithIndex, IQueueConsumer consumer)> CreateBatchConsumer(IQueueConfig config)
        {
            var ibmConfig = (IBMConfig)config;
            var queue = GetOrCreateQueue(ibmConfig.QueueName);
            if (!queue.IsQueueCreated) return null;

            var result = queue.CreateBatchConcurrentConsumer(ibmConfig);
            return result?.Select(a => (a.nameWithIndex, a.consumer)).ToList();
        }

        public bool IsRunning(string queueName)
        {
            return true;
        }

        public void ReplyToDynamicQueueName(IBMReplyMessage replyModel)
        {
            
            if(!SystemSettings.IBMQueueRequestOptions.EnableDynamicallyCreateNewQueue)
            {
                _logger.LogWarning($"EnableDynamicallyCreateNewQueue is disabled. replyQname: {replyModel.ReplyTo}, coId : {replyModel.CorrelationID}, reqId : {replyModel.RequestId}, replyMsg {replyModel.Message}");
                return;
            }

            var handler = _producerDynamicHandler.GetOrCreate(_producerConfig, _connectionConfig, replyModel.ReplyToStr);
            
            if(handler != null)
                handler.Send(replyModel);
            else 
                _logger.LogWarning($"failed to create q dynamically. replyQname: {replyModel.ReplyTo}, coId : {replyModel.CorrelationID}, reqId : {replyModel.RequestId}, replyMsg {replyModel.Message}");

        }

        public bool SendToProducerQueueName(IBMReplyMessage reply)
        {
            if (!CheckConnectivity())
            {
                _logger.LogError($"Can NOT Connect To ProducerQ : {reply.ReplyToStr}");
                return false;
            }

            if (!_queues.TryGetValue(reply.ReplyToStr, out var queue))
            {
                _logger.LogError($"Can NOT find ProducerQ : {reply.ReplyToStr}");
                return false;
            }

            if (queue.Send(reply))
            {
                _logger.LogInformation($"msg sent to ProducerQ : {reply.ReplyToStr} successfully");
                return true;
            }

            _logger.LogWarning($"error sending reply. q: {reply.ReplyToStr}");


            if (!SystemSettings.IBMQueueRequestOptions.EnableDynamicallyCreateNewQueue)
            {
                _logger.LogWarning($"EnableDynamicallyCreateNewQueue is disabled. ErrorQname: {reply.ReplyToStr}Exception, coId : { reply.CorrelationID}, reqId : {reply.RequestId}, replyMsg {reply.Message}");
                return false;
            }

            _logger.LogWarning($" try to send reply message to exception queue");
            ReplyToDynamicQueueName(new IBMReplyMessage
            {
                CorrelationID = ExtensionMethods.GetCorrelationIdFirsPart() + ":" + Guid.NewGuid().ToString().Replace("-", "") + "-" + reply.RequestId,
                ReplyToStr = $"{reply.ReplyToStr}Exception",
                DeliveryMode = reply.DeliveryMode,
                Properties = reply.Properties,
                Message = reply.Message,
                RequestId = reply.RequestId
            });

            return false;
        }

        public void Dispose()
        {
            try
            {
                _producerConnectionHandler?.Dispose();
                _producerDynamicHandler?.Dispose();

                foreach (var queue in _queues)
                {
                    queue.Value?.Dispose();
                }
                _queues.Clear();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"error disposing IBMMessagingSterategy. msg:{ex.Message}");
            }
        }

        #region private methods

        private bool CheckConnectivity()
        {
            if (_producerConnectionHandler.ConnectionStarted()) return true;

            _producerConnectionHandler.TryToStartConnection();

            if (!_producerConnectionHandler.ConnectionStarted())
            {
                _logger.LogError("can not start connection");
                return false;
            }

            return true;
        }

        private IBMQueue GetOrCreateQueue(string queuename)
        {
            if (_queues.TryGetValue(queuename, out var queue))
                return queue;

            lock (_createQueueObject)
            {
                if (!_queues.ContainsKey(queuename))
                {
                    var newQueue = new IBMQueue(_connectionConfig, queuename, _logger);
                    _queues.AddOrUpdate(queuename, newQueue, (x, y) => newQueue);
                }
            }

            return _queues[queuename];
        }

        #endregion

    }
}
