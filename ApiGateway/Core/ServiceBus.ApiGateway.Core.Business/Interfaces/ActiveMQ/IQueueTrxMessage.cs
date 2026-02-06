using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;
using System;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.ActiveMQ
{

    public interface IQueueTrxMessage: IQueueBaseMessageInternal
    {
        string TransactionId { get; set; }
        int Index { get; set; }
        QueueExecutorZone RequestZone { get; set; }
        int RsCode { get; set; }
        bool SkipFailedReverse { get; set; }
        bool Irreversible { get; set; }
        int PaymentTimeout { get; set; }
        bool IsAllSubTrxSuccess { get; set; }
        int? State { get; set; }
        public DateTime IssueDate { get; set; }
    }
}
