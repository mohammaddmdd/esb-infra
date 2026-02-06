using IBM.XMS;
using Microsoft.Extensions.Logging;
using ServiceBus.QueueProvider.Contract.IBM;

namespace ServiceBus.QueueProvider.IBM.Queue.Consumer.IBMConsumers
{
    /// <summary>
    /// Async Consumer
    /// </summary>
    internal class IBMConsumer : IBMConsumerTemplateMethod
    {
        public IBMConsumer(string queuenameWithIndex, IConnectionFactory connectionFactory, IBMConfig config, Action<object> onMessage, ILogger logger)
        {
            CreateConsumer(queuenameWithIndex, connectionFactory, config, logger);
            if (Consumer != null)
            {
                var listener = new MessageListener(onMessage);
                Consumer.MessageListener = listener;
                StartConnectionWithGaurd();
            }
        }

        //public IBMConsumer(string queuenameWithIndex, IConnectionFactory connectionFactory, IBMConfig config, MessageListener listener, ILogger logger)
        //{
        //    CreateConsumer(queuenameWithIndex, connectionFactory, config, logger);
        //    if (Consumer != null)
        //    {
        //        Consumer.MessageListener = listener;
        //        Connection.Start();
        //    }
        //}

    }
}
