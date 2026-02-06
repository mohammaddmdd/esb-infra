using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.QueueProvider.Contract.IBM
{
    public class IBMReplyMessage
    {
        public string Message { get; set; }
        public string RequestId { get; set; }
        public string CorrelationID { get; set; }
        public int DeliveryMode { get; set; }
        public object ReplyTo { get; set; }
        public string ReplyToStr { get; set; }
        public List<IBMMqProperty> Properties { get; set; }
    }
}
