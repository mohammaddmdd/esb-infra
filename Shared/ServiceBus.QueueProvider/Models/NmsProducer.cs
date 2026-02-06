using Apache.NMS;
using Apache.NMS.Util;
using ServiceBus.QueueProvider.Interfaces;

namespace ServiceBus.QueueProvider.Models
{
    public class NmsProducer : INmsProducer
    {
        public ISession Session { get; set; }
        public IMessageProducer Producer { get; set; }

        public static INmsProducer CreateNmsProducer(IConnection connection, AcknowledgementMode acknowledgementMode, string destination, MsgDeliveryMode deliveryMode = MsgDeliveryMode.NonPersistent)
        {
            var session = connection.CreateSession(acknowledgementMode);
            var producerDestination = SessionUtil.GetDestination(session, destination);
            var producer = session.CreateProducer(producerDestination);
            producer.DeliveryMode = deliveryMode;
            var nmsFactory = new NmsProducer
            {
                Session = session,
                Producer = producer
            };

            return nmsFactory;
        }
    }
}
