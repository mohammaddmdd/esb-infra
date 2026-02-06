using System;

namespace JobManagementApi.DomainModels
{
    public class DomainArdTransaction
    {
        public Guid InvoiceId { get; set; }
        public int ClientId { get; set; }
        public long Amount { get; set; }
        public string DocNumber { get; set; }
        public string SecondDocNumber { get; set; }
        public string ErrorCode { get; set; }
        public string RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string TransactionCode { get; set; }
        public short TransferState { get; set; }
        public string SrcAccNo { get; set; }
        public string DestAccList { get; set; }
        public string EscrowAccNo { get; set; }
        public string PaymentId { get; set; }
        public string SecondPaymentId { get; set; }
        public string Message { get; set; }
    }
}
