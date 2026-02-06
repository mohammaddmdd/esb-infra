using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.IBMImpl;
using ServiceBus.QueueProvider.IBM.Queue.Producer.DynamicProducer;
using ServiceBus.QueueProvider.Contract.IBM;

namespace ServiceBus.QueueProvider.IBM.HandlerFactory
{
    public class IBMMessagingSterategyFactory : IIBMMessagingSterategyFactory
    {
        private readonly ILogger<IBMMessagingSterategy> _logger;
        private readonly IBMDynamicProducerHandler _producerDynamicHandler;

        public IBMMessagingSterategyFactory(ILogger<IBMMessagingSterategy> logger, IBMDynamicProducerHandler producerDynamicHandler)
        {
            _logger = logger;
            _producerDynamicHandler = producerDynamicHandler;
        }

        public IIBMMessagingSterategy Create(IBMConnectionConfig config)
        {
            return new IBMMessagingSterategy(_logger, config, _producerDynamicHandler);
        }
    }
}
