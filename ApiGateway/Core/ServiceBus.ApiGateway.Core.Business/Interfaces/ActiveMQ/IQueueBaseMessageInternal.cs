using System;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{
    public interface IQueueBaseMessageInternal
    {
        string MessageBody { get; set; }
        string ExtraData { get; set; }
        string RequestId { get; set; }
        int ClientId { get; set; }
        int DataKind { get; set; }
        string DataKindName { get; set; }
        DateTime CreateDateTime { get; set; }
        bool? SendAckBefore { get; set; }
        public string SenderNodeKey { get; set; }
        bool? BtsCall { get; set; }
    }
}
