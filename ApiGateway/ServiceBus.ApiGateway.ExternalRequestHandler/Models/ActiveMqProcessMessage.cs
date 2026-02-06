using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Apache.NMS;
using ServiceBus.ApiGateway.ExternalRequestHandler.Interface;

namespace ServiceBus.ApiGateway.Infra.ExternalRequestHandler.Models
{
    public sealed class ActiveMqProcessMessage: IActiveMqProcessMessage
    {
        public string Responsebody { get; set; }
        public string RequestId { get; set; }
        public string NMSCorrelationID { get; set; }
        public IDestination NMSReplyTo { get; set; }
        public MsgDeliveryMode DeliveryMode { get; set; }
        public MsgPriority Priority { get; set; }

        public ActiveMqProcessMessage(string requestId,string responsebody, string nmsCorrelationId, IDestination nmsReplyTo, MsgDeliveryMode deliveryMode, MsgPriority priority)
        {
            Responsebody = responsebody;
            RequestId = requestId;
            NMSCorrelationID = nmsCorrelationId;
            NMSReplyTo = nmsReplyTo;
            DeliveryMode = deliveryMode;
            Priority = priority;
        }

        public static IActiveMqProcessMessage Create(string requestId,string responsebody, string nmsCorrelationId, IDestination nmsReplyTo, MsgDeliveryMode deliveryMode= MsgDeliveryMode.Persistent, MsgPriority priority= MsgPriority.VeryHigh)
        {
            return new ActiveMqProcessMessage(requestId,responsebody,nmsCorrelationId, nmsReplyTo, deliveryMode, priority);
        }

        public static IActiveMqProcessMessage Create(string requestId, ITextMessage message ,string responsebody, MsgDeliveryMode deliveryMode = MsgDeliveryMode.Persistent, MsgPriority priority = MsgPriority.VeryHigh)
        {
            return new ActiveMqProcessMessage(requestId,responsebody,  message.NMSCorrelationID, message.NMSReplyTo, deliveryMode, priority);
        }
    }
}
