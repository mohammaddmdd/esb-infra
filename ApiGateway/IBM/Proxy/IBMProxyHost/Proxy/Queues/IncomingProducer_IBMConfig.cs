using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.QueueProvider.Contract.IBM;

namespace IBMProxy.Queues
{
    public class IncomingProducer_IBMConfig : IIncomingProducerConfig
    {
        public IBMConnectionConfig ConnectionConfig { get; set; }
        public string Queuename { get; set; }
        public IBMAcknowledgeMode AckMode { get; set; }
        public int DeliveryMode { get; set; }
    }
}
