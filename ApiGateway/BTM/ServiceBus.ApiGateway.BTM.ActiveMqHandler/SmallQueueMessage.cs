using Apache.NMS;
using System;

namespace ServiceBus.ApiGateway.BTM.ActiveMqHandler
{
    public class SmallQueueMessage
    {
        public int ClientId { get; set; }
        public string CoRelationId { get; set; }
        public string DataKindName { get; set; }
        public int DataKind { get; set; }
        public string RequestId { get; set; }
        public string TransactionId { get; set; }
        public string MessageBody { get; set; }
        public string QueueName { get; set; }
        public TimeSpan TimeToLive { get; set; }
        public TimeSpan TimeOut { get; set; }
        public MsgPriority MsgPriority { get; set; }
        public int RetryCount { get; set; }
        public string ExtraData { get; set; }
    }
}
