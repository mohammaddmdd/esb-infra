using System;
using ServiceBus.ApiGateway.BTM.Business;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.TransactionModels;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{

    public interface IReverseCollectionItem
    {
        string RequestTransactionId { get; set; }
        string TransactionId { get; set; }
        string RequestId { get; set; }
        int FlowIndex { get; set; }
        IReverseManager ReverseManager { get; set; }
        bool IsReversed { get; set; }
        IDomainReverseTransaction ReverseTransaction { get; set; }
    }
    public class ReverseCollectionItem: IReverseCollectionItem
    {
        public string RequestTransactionId { get; set; }
        public string TransactionId { get; set; }
        public string RequestId { get; set; }
        public int FlowIndex { get; set; }
        public IReverseManager ReverseManager { get; set; }
        public bool IsReversed { get; set; }
        public IDomainReverseTransaction ReverseTransaction { get; set; }
    }
}
