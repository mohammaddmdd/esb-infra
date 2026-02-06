using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.BTM.Models
{
    [Table("ArdPaymentInvoiceItems", Schema = "dbo")]
    public class ArdPaymentInvoiceItem : Entity
    {
        [Key]
        public long Id { get; set; }
        public string DestinationAccountNumber { get; set; }
        public string DestinationComment { get; set; }
        public long Amount { get; set; }
        public string EscrowAccountNumber { get; set; }
        public string EscrowComment { get; set; }
        public string PaymentId { get; set; }
        public int InvoiceId { get; set; }

        [ForeignKey("InvoiceId")]
        public virtual ArdPaymentInvoice ArdPaymentInvoice { get; set; }
    }
}
