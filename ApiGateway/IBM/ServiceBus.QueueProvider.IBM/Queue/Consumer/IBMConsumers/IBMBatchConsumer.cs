using IBM.XMS;
using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.Contract.IBM;

namespace ServiceBus.QueueProvider.IBM.Queue.Consumer.IBMConsumers
{
    /// <summary>
    /// Sync Consumer
    /// </summary>
    public class IBMBatchConsumer : IBMConsumerTemplateMethod
    {
        public IBMBatchConsumer(string queuenameWithIndex, IConnectionFactory connectionFactory, IBMConfig config, ILogger logger)
        {
            CreateConsumer(queuenameWithIndex, connectionFactory, config, logger);
            StartConnectionWithGaurd();
        }
    }
}
