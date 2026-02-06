using System;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace Mediator.In.Edgham.Ghavamin.InstallmentPayment.Start.Models
{
    public interface IMoreDetail
    {
    }
    public class IssueDocument
    {
        public IMoreDetail MoreDetail { get; set; }
        public TransactionKind TransactionKind { get; set; }
        public string SourceAccount { get; set; }
        public long SourceAmount { get; set; }
        public string DocumentItemType { get; set; }
        public string TransactionId { get; set; }
        public List<DocumentItem> DocumentItem { get; set; }
        public string DocumentTitle { get; set; }

    }

    public class DocumentItem
    {
        public bool? IsDebtor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public decimal Amount { get; set; }
        public string Comment { get; set; }
        public List<Detail> SystemMetaData { get; set; }
    }
    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
    [Serializable]
    public class InstallmentPaymentDetail : IMoreDetail
    {
        public string ContractNumber { get; set; }
    }
}
