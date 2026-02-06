using IBMProxy.Configs;

namespace IBMProxy.Queues
{
    public interface IQueue 
    {
        public IBMConsumerConfig Consumer { get; set; }
        public IncomingProducer_IBMConfig Producer { get; set; }
    }
}
