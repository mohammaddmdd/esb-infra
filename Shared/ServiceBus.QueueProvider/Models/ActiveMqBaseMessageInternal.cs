using System;
using ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ;

namespace ServiceBus.QueueProvider.Models
{
    public abstract class ActiveMqBaseMessageInternal : IQueueBaseMessageInternal
    {
        public string MessageBody { get; set; }
        public string ExtraData { get; set; }
        public string RequestId { get; set; }
        public int ClientId { get; set; }
        public int DataKind { get; set; }
        public string DataKindName { get; set; }
        public DateTime CreateDateTime { get; set; } = DateTime.MinValue;
        public bool? SendAckBefore { get; set; }
        public string SenderNodeKey { get; set; }
        public bool? BtsCall { get; set; } = false;
    }
}
