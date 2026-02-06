using Apache.NMS;

namespace ServiceBus.QueueProvider.Interfaces
{
    public interface INmsConsumer
    {
        ITemporaryQueue TemporaryQueue { get; set; }
        IDestination Destination { get; set; }
        ISession Session { get; set; }
        IMessageConsumer Consumer { get; set; }
    }
}
