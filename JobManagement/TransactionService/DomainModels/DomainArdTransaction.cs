using System;
using System.Collections.Generic;
using System.Text;

namespace TransactionService.DomainModels
{
    public class DomainArdTransaction
    {
        public string InvoiceId { get; set; }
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
        public string ClientName { get; set; }
        public string TokenId { get; set; }

        public string BillSerialNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
    }
}
