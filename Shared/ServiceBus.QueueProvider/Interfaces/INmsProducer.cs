using Apache.NMS;

namespace ServiceBus.QueueProvider.Interfaces
{
    public interface INmsProducer
    {
        ISession Session { get; set; }
        IMessageProducer Producer { get; set; }
    }
}
