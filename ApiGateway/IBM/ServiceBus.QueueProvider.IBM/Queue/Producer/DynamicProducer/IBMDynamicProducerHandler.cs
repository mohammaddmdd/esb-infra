using Microsoft.Extensions.Logging;
using System.Collections.Concurrent;
using ServiceBus.QueueProvider.Contract.IBM;

namespace ServiceBus.QueueProvider.IBM.Queue.Producer.DynamicProducer
{
    public class IBMDynamicProducerHandler : IDisposable
    {
        #region properties & constructors
        private readonly ILogger<IBMDynamicProducerHandler> _logger;
        private readonly ILoggerFactory _loggerFactory;
        private readonly object _createQueueObject = new();

        //sensitive resources
        private readonly ConcurrentDictionary<string, DynamicProducer> _dynamicProducers = new();

        public IBMDynamicProducerHandler(ILogger<IBMDynamicProducerHandler> logger, ILoggerFactory loggerFactory)
        {
            _logger = logger;
            _loggerFactory = loggerFactory;
        }
        #endregion

        internal DynamicProducer GetOrCreate(IBMProducerConfig producerConfig, IBMConnectionConfig connectionConfig, string queuename)
        {
            try
            {
                if (_dynamicProducers.TryGetValue(queuename, out var handler))
                    return handler;

                lock (_createQueueObject)
                {
                    if (!_dynamicProducers.ContainsKey(queuename))
                    {
                        var newHandler = new DynamicProducer(_loggerFactory.CreateLogger<DynamicProducer>(), connectionConfig.Clone(queuename));
                        if (newHandler.TryToCreate(producerConfig.Clone(queuename)))
                        {
                            _dynamicProducers.TryAdd(queuename, newHandler);
                            _logger.LogInformation($"Q : {queuename} created dynamically. Total num of dynamic producers : {_dynamicProducers.Count}");
                        }
                        else
                        {
                            _logger.LogError($"Can not Create Producer Dynamically. Q: {queuename}. addr:{connectionConfig.ConnectionString}");
                            return null;
                        }
                    }
                }

                if (_dynamicProducers.TryGetValue(queuename, out var foundedHandler))
                    return foundedHandler;
                else
                    return null;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"creating dynamic Producer failed. Q: {queuename}. addr:{connectionConfig.ConnectionString}.msg : {ex.Message}");
                return null;
            }
        }

        public void Dispose()
        {
            try
            {
                foreach (var handler in _dynamicProducers)
                    handler.Value?.Dispose();

                _dynamicProducers.Clear();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"error disposing IBMDynamicHandler. msg:{ex.Message}");
            }
        }

    }
}
