using System;

namespace TransactionService.DomainModels
{
    [Serializable]
    public class DomainTransaction
    {
        public string TransactionId { get; set; }
        public int ClientId { get; set; }
        public TransactionState State { get; set; }
    }   

    public enum TransactionState
    {
        Initial,
        AddToQueue,
        UpdateInRedis
    }
}
