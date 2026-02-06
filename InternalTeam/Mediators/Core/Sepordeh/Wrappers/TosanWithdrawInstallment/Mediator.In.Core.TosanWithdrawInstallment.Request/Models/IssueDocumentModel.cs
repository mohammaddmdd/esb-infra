namespace Mediator.In.Core.TosanWithdrawInstallment.Request.Models
{
    public class IssueDocumentModel
    {
        public string TransactionId { get; set; }
        public string DocumentTitle { get; set; }
        public List<DocumentItem> DocumentItem { get; set; }
    }

    public class DocumentItem
    {
        public bool IsDeptor { get; set; }
        public string AccountNumber { get; set; }
        public string DocumentItemType { get; set; }
        public string BranchCode { get; set; }
        public long Amount { get; set; }
        public string Comment { get; set; }
        public List<Detail> SystemMetaData { get; set; }
    }

    public class Detail
    {
        public string Key { get; set; }
        public string Value { get; set; }
    }
}
