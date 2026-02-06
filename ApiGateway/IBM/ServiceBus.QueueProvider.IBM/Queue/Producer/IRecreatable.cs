using IBM.XMS;

namespace ServiceBus.QueueProvider.IBM.Queue.Producer
{
    public interface IRecreatable
    {
        void Recreate(IConnection connection);
    }
}
