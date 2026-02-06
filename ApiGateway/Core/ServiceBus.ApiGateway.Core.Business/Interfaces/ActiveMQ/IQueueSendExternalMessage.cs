using System;
using System.Collections.Generic;
using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{
    public interface IQueueSendExternalMessage
    {
        string CorrelationId { get; set; }
        string ConnectionName { get; set; }
        string ConnectionUriString { get; set; }
        string WriteQueue { get; set; }
        string ReadQueue { get; set; }// set value to temp for ITemporaryQueue
        string TextContent { get; set; }
        byte[] ByteContent { get; set; }
        object ObjectContent { get; set; }
        bool IsAsync { get; set; }
        TimeSpan RequestTimeout { get; set; }
        string ExtraData { get; set; }
        string UserName { get; set; }
        string Password { get; set; }
        MsgPriority Priority { get; set; }
        string RequestId { get; set; }
        bool ConsumerListenerIsActive { get; set; }
        QueueRequestReadWrite ReadWriteMode { get; set; }
        AcknowledgementMode AcknowledgementMode { get; set; }
        public List<Tuple<ActiveMqPropertyType, string, object>> properties { get; set; }
        public bool SendNmsReplyTo { get; set; }
        public int ConsumerConcurrentCount { get; set; }
        public bool EnableTtl { get; set; }
        public MsgDeliveryMode DeliveryMode { get; set; }
    }
}
