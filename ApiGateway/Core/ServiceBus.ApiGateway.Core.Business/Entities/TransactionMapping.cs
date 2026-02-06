namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class TransactionMapping : Entity
    {
        public long Id { get; set; }
        public string TransactionId { get; set; }
        public long SequenceNumber { get; set; }
        public int ClientId { get; set; }
        public int TransactionDate { get; set; }
        public long InternalRefnumber { get; set; }
        public long InternalSequenceCounter { get; set; }
    }
}
