using ServiceBus.ApiGateway.Core.Business.Entities;

namespace IBMProxy.Queues
{
    public enum SourceType
    {
        ESB, 
        Core,
        CentralBank
    }

    public class ProxyQueue
    {
        public SourceType SourceType {  get; set; } 
        public string ServiceName { get; set; }
        public IBMQueue ProxyCentralBank { get; set; }
        public string ProxyCentralBankStr { get; set; }
        //public IBMQueue SourceQueue { get; set; }
        //public string SourceQueueStr { get; set; }
    }
}
