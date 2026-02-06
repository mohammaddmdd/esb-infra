using System;
using System.ComponentModel.DataAnnotations;


namespace ServiceBus.ApiGateway.Core.Business.Entities
{
    public class TransactionsFailedToProcessOverQueue
    {
        [Key]
        public long Id { get; set; }
        public string BatchTransaction { get; set; }
        public string TransactionId { get; set; }
        public string RequestId { get; set; }
        public string ExecuterZone { get; set; }
        public string TransactionKinds { get; set; }
        public string CorrelationId { get; set; }
        public DateTime InsertDate { get; set; }
    }
}
