namespace ServiceBus.ApiGateway.BTS.Contracts.Transactions.Filters
{
    public class TransactionExistenceFilter
    {
        public string TransactionId { get; set; }
        public string RequestId { get; set; }
        public int ClientId { get; set; }
        public bool BypassTrxDate { get; set; } = false;
    }
}
