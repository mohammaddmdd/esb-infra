namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public class DomainReverseJobInfo
    {
        public int RetryCount { get; set; }
        public string TransactionId { get; set; }
    }
}
