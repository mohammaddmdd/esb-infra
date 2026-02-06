using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Models;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{
    public interface IQueueReplyMessage
    {
        string ReplyMessage { get; set; }
        string RequestId { get; set; }
        string NMSCorrelationID { get; set; }
        IDestination NMSReplyTo { get; set; }
        MsgDeliveryMode DeliveryMode { get; set; }
        TimeSpan TimeToLive { get; set; }
        public List<ActiveMqProperty> Properties { get; set; }

    }
}
