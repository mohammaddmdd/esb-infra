using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.BTM.Models
{
     public class ArdTransactionItem : BaseModel
    {
        [Key]
        public long Id { get; set; }
        public string DestinationAccountNumber { get; set; }
        public string DestinationComment { get; set; }
        public long Amount { get; set; }
        public string EscrowAccountNumber { get; set; }
        public string EscrowComment { get; set; }
        public string PaymentId { get; set; }
        public int ArdTransactionId { get; set; }
        [ForeignKey("ArdTransactionId")] 
        public virtual ArdTransaction ArdTransaction { get; set; }
        public Nullable<DateTime> BaseDateTime { get; set; }
    }
}
