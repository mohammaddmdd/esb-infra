using Apache.NMS;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;
using System.Collections.Generic;

namespace ServiceBus.QueueProvider.Models
{
    public class QueueMessage
    {
        public string QueueName { get; set; }
        public string MessageBody { get; set; }
        public string ExtraData { get; set; }
        public string RequestId { get; set; }
        public int ClientId { get; set; }
        public int DataKind { get; set; }
        public string DataKindName { get; set; }
        public DateTime CreateDateTime { get; set; }

        public string CoRelationId { get; set; }

        public MsgPriority MsgPriority { get; set; }

        public TimeSpan TimeToLive { get; set; }

        public TimeSpan TimeOut { get; set; }

        public List<ActiveMqProperty> Properties { get; set; }
        public string ReplyTo { get; set; }
    }
}
