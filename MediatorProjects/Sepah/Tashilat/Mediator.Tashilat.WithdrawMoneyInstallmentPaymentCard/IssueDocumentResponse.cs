namespace Mediator.Tashilat.WithdrawMoneyInstallmentPaymentCard
{
    public class IssueDocumentResponse
    {
        public bool IsSuccess { get; set; }
        public int RsCode { get; set; }
        public string Message { get; set; }
        public string TransactionDate { get; set; }
        public string TransactionCode { get; set; }
        public string DocumentNumber { get; set; }
    }
}