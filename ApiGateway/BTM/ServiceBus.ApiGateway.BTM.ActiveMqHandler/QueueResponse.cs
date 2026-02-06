using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler
{
    public class QueueResponse
    {
        public string Responsebody { get; set; }
        public string RequestId { get; set; }
        public string NMSCorrelationID { get; set; }
        public IDestination NMSReplyTo { get; set; }
        public string ReplyToName { get; set; }
        
    }
}
