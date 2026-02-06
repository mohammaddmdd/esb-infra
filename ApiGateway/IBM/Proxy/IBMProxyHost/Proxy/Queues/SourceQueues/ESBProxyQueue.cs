using IBMProxy.Configs;

namespace IBMProxy.Queues.SourceQueues
{
    public class ESBProxyQueue : ISourceQueue
    {
        private IBMConsumerConfig _ESBToProxy_Consumer;
        private IncomingProducer_IBMConfig _ProxyToESB_Producer;

        public IBMConsumerConfig Consumer { get { return _ESBToProxy_Consumer; } set { _ESBToProxy_Consumer = value; } }
        public IncomingProducer_IBMConfig Producer { get { return _ProxyToESB_Producer; } set { _ProxyToESB_Producer = value; } }

    }
}
