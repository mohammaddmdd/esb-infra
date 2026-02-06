using Apache.NMS;

namespace ServiceBus.ApiGateway.ExternalRequestHandler.Interface
{
    public interface IActiveMqProcessMessage
    {
        public string Responsebody { get; set; }
        public string RequestId { get; set; }
        string NMSCorrelationID { get; set; }
        IDestination NMSReplyTo { get; set; }
        MsgDeliveryMode DeliveryMode { get; set; }
        MsgPriority Priority { get; set; }
    }
}
