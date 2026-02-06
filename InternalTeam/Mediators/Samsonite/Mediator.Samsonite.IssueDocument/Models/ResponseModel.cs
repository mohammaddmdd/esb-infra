namespace Mediator.In.Samsonite.IssueDocument.Models
{
    internal class ResponseModel
    {
        public string requestId { get; set; }
        public string Transactiondate { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
        public string error { get; set; }
        public string status { get; set; }

    }
}
