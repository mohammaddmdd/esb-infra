using Microsoft.Extensions.Options;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler.ListenerBilders
{
    public class ListenerConfiguration
    {
        public string Destination { get; set; }
        public string ServiceName { get; set; }
        public int ConcurrentConsumers { get; set; }
        public int AcknowledgementMode { get; set; }
        public bool IsQueueEnable { get; set; }
        public string QueueUserName { get; set; }
        public string QueuePassWord { get; set; }
        public string ConnectionUri { get; set; }
    }

}

