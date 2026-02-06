using ServiceBus.QueueProvider.Contract;

namespace ServiceBus.QueueProvider.IBM.Queue.Consumer.ConcurrentConsumer
{
    public class IBMConsumerWrapper<T> : IQueueConsumer<T> where T : IBMConcurrentBatchConsumer
    {
        public T MessageConsumer { get; }

        public IBMConsumerWrapper(T consumer)
        {
            MessageConsumer = consumer;
        }

        public void RecreateConsumer(string nameWithIndex)
        {
            MessageConsumer.RecreateBrokenConsumer(nameWithIndex);
        }

        public object Receive(string nameWithIndex, int waitForReciveMessage)
        {
            return MessageConsumer.Receive(nameWithIndex, waitForReciveMessage);
        }
    }
}
