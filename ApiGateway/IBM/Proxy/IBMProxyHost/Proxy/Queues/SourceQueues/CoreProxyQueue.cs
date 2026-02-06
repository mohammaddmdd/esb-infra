using IBMProxy.Configs;

namespace IBMProxy.Queues.SourceQueues
{
    public class CoreProxyQueue : ISourceQueue
    {
        private IBMConsumerConfig _CoreToProxy_Consumer;
        private IncomingProducer_IBMConfig _ProxyToCore_Producer;

        public IBMConsumerConfig Consumer { get { return _CoreToProxy_Consumer; } set { _CoreToProxy_Consumer = value; }}
        public IncomingProducer_IBMConfig Producer { get { return _ProxyToCore_Producer; } set { _ProxyToCore_Producer = value; }} 

    }
}
