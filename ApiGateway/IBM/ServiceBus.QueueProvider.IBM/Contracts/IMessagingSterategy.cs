namespace ServiceBus.QueueProvider.Contract
{
    public interface IMessagingSterategy
    {
        bool IsRunning(string queueName);
    }
}
