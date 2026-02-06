using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Infra.MessageQueue
{
    public class QueueResponseMessageModel
    {
        public int StatusCode { get; set; }
        
        public string ContentType { get; set; }
        
        public object Body { get; set; }
        
        public List<Header> Headers { get; set; }
    }

    public class QueueResponseMessageModelWithClaim : QueueResponseMessageModel
    {
        public object Claim { get; set; }
        public object TransactionClaim { get; set; }
    }
}
