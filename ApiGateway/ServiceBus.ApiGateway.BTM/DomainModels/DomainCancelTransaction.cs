using ServiceBus.ApiGateway.BTM.Models;

namespace ServiceBus.ApiGateway.BTM.DomainModels
{
    public class DomainCancelTransaction
    {
        public int Id { get; set; }
        public short TransferResult { get; set; }
        public string TransactionId { get; set; }
        public Transaction Transaction { get; set; }
    }
}
