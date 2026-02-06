using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace TransactionService.Models
{
    public class ArdTransaction
    {
        [Key]
        public int Id { get; set; }
        public short TransferResult { get; set; }
        public string SourceAccountNumber { get; set; }
        public string DocNumber { get; set; }
        public long TotalAmount { get; set; }
        public string PaymentId { get; set; }
        public string SecondPaymentId { get; set; }
        public string DestinationTransferInfoList { get; set; }
        public string EscrowAccountNumber { get; set; }
        public string SecondDocNumber { get; set; }
        public string ErrorCode { get; set; }
        public string RsCode { get; set; }
        public bool IsSuccess { get; set; }
        public string TransactionCode { get; set; }
        public string Message { get; set; }
        public string BillSerialNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        [MaxLength(50)]
        public string TransactionId { get; set; }
    }
}
