namespace ServiceBus.ApiGateway.BTS.Contracts.DepositStateChangesTransactions
{
    public class AhkamTransactionFilterModel
    {
        public string LetterNumber { get; set; }
        public string AccountNumber { get; set; }
        public string PersonCode { get; set; }
        public string RequestId { get; set; }
    }
}
