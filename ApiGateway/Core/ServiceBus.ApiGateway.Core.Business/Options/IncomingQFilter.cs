using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Options
{
    public class IncomingQFilter
    {
        public Dictionary<string, QueueOption> Queues { get; set; }  

        public void Set(IncomingQFilter incomingQFilter)
        {
            Queues = incomingQFilter.Queues;
        }
    }

    public class QueueOption
    {
        public string QName { get; set; }
        public int? MaxIncomingRequestCount { get; set; }
        public int? MaxIncomingRequestCheckingInterval { get; set; }
        public int? ConcurrentConsumers { get; set; }

    }
}
