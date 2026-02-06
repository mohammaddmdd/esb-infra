using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.DepositStateChangesTransactions
{
    public class DepositStateChangesTransaction : BaseTransactionModel
    {
        public int Organization { get; set; }
        public string LetterNumber { get; set; }
        public int PersonType { get; set; }
        public string PersonCode { get; set; }
        public decimal BlockAmount { get; set; }
        public decimal? BlockedAmount { get; set; }
        public string AccountNumber { get; set; }
        public string DueDate { get; set; }
        public string ErrorCode { get; set; }
        public string TransactionCode { get; set; }
        public string BlockLetterNumber { get; set; }
        public string LetterCause { get; set; }
        public string BlockTypes { get; set; }
        public string BlockOrUnBlockLetterId { get; set; }
        public string Port { get; set; }
        public long? TrackingCode { get; set; }
        public string Password { get; set; }
        public string TraceNumber { get; set; }
        public string DepositTraceNumber { get; set; }
        public string WithdrawTraceNumber { get; set; }
    }
}
