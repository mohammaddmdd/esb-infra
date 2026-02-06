using TransactionService.Models;

namespace TransactionService.DomainModels
{
    public class DomainCancelTransaction
    {
        public int Id { get; set; }
        public short TransferResult { get; set; }
        public string TransactionId { get; set; }
        public Transaction Transaction { get; set; }
    }
}
