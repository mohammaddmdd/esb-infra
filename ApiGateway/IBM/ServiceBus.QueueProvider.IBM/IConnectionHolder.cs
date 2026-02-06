namespace ServiceBus.QueueProvider.IBM
{
    public interface IConnectionHolder
    {
        void OnException(Exception ex);
    }
}
