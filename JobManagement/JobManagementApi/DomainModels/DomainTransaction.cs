using System;
using System.Collections.Generic;
using System.Text;

namespace JobManagementApi.DomainModels
{
    class DomainTransaction
    {
        public Guid TransactionId { get; set; }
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
