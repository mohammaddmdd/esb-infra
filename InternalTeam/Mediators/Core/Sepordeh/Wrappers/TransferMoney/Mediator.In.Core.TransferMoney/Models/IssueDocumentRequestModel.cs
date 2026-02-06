namespace Mediator.In.Core.TransferMoney.Start.Models
{
    internal class IssueDocumentRequestModel
    {
        public bool ShowDocumentNumber { get; set; }
        public string TransactionId { get; set; }
        public string TransferBillNumber { get; set; }
        public string DocumentTitle { get; set; }
        public List<DocumentItem> DocumentItem { get; set; }
    }

    internal class DocumentItem
    {
        public bool? IsDebtor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public decimal Amount { get; set; }
        public string Comment { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public string BranchCode { get; set; }
        public List<Detail> UserMetaData { get; set; }
        public List<Detail> SystemMetaData { get; set; }
    }
}
