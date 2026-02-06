using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System.ComponentModel;

namespace Mediator.Tashilat.GetContractInfoByContractNumber
{
    public class InstallmentPaymentRequestObject
    {
        [Description("شماره حساب مبدا")]
        [JsonProperty(PropertyName = "SourceDepositNumber")]
        public string SourceDepositNumber { get; set; }

        [Description("شماره قرارداد")]
        [JsonProperty(PropertyName = "ContractNumber")]
        public string ContractNumber { get; set; }

        [Description("مبلغ قسط")]
        [JsonProperty(PropertyName = "Amount")]
        public string Amount { get; set; }

        [Description("کد شعبه")]
        [JsonProperty(PropertyName = "BranchCode")]
        public string BranchCode { get; set; }

        [Description("شماره قسط")]
        [JsonProperty(PropertyName = "InstallmentNumber")]
        public string InstallmentNumber { get; set; }

        [Description("تعداد قسط")]
        [JsonProperty(PropertyName = "InstallmentCount")]
        public string InstallmentCount { get; set; }
        public List<Detail> SystemMetaData { get; set; }


    }
    public interface IMoreDetail
    {
    }

    [Serializable]
    public class InstallmentPaymentDetail : IMoreDetail
    {
        public string ContractNumber { get; set; }
    }
    public class IssueDocument
    {
        public IssueDocument()
        {
        }
        public IMoreDetail MoreDetail { get; set; }
        public TransactionKind TransactionKind { get; set; }
        public string SourceAccount { get; set; }
        public long SourceAmount { get; set; }
        public string TitleComment { get; set; }
        public string SourceComment { get; set; }
        public string TransferBillNumber { get; set; }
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
}
