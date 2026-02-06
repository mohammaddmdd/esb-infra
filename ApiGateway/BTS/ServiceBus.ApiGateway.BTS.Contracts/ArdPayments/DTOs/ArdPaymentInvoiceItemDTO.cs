using System;

namespace ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.DTOs
{
    public class ArdPaymentInvoiceItemDTO
    {
        public long Id { get; set; }
        public string DestinationAccountNumber { get; set; }
        public string DestinationComment { get; set; }
        public long Amount { get; set; }
        public string EscrowAccountNumber { get; set; }
        public string EscrowComment { get; set; }
        public string PaymentId { get; set; }
        public int InvoiceId { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int Version { get; set; }
    }
}
