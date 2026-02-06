using System;
using System.Collections.Generic;

namespace ServiceBus.ApiGateway.BTS.Contracts.ArdPayments.DTOs
{
    public class ArdPaymentInvoiceDTO
    {
        public int InvoiceId { get; set; }
        public DateTime ExpirationTime { get; set; }
        public int ClientId { get; set; }
        public string TransactionId { get; set; }
        public long Amount { get; set; }
        public string ClientTimeStamp { get; set; }
        public string RedirectAddress { get; set; }
        public string SrcAccNo { get; set; }
        public string DestAccList { get; set; }
        public string EscrowAccNo { get; set; }
        public string PaymentId { get; set; }
        public string SecondPaymentId { get; set; }
        public short GateMode { get; set; }
        public string BranchUserName { get; set; }
        public short TransferState { get; set; }
        public string DocNumber { get; set; }
        public string SecondDocNumber { get; set; }
        public string ErrorCode { get; set; }
        public string TokenId { get; set; }
        public string SourceComment { get; set; }
        public string EscrowComment { get; set; }
        public DateTime TokenExpDate { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int CreatedBy { get; set; }
        public int UpdatedBy { get; set; }
        public int Version { get; set; }
        public ICollection<ArdPaymentInvoiceItemDTO> ArdPaymentInvoiceItems { get; set; }
    }
}
