namespace Mediator.In.Core.WithdrawIssue.End.Models
{
    public class IssueDocumentResponseModel
    {
        public string DocumentNumber { get; set; }
        public bool IsSuccess { get; set; }
        public string Message { get; set; }
        public int RsCode { get; set; }
        public string Transactiondate { get; set; }
        public string TransactionId { get; set; }
        public string TransactionCode { get; set; }
    }
}
