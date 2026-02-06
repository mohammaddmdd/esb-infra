
namespace ServiceBus.QueueProvider.Contract
{
    public interface IQueueConsumer  
    {
        void RecreateConsumer(string nameWithIndex);
        object Receive(string nameWithIndex, int waitForReciveMessage);
    }

    public interface IQueueConsumer<T> : IQueueConsumer
    {
        public T MessageConsumer { get; }
        
    }
}
