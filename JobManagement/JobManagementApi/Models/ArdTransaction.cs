using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace JobManagementApi.Models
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
        public string BillSerialNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }


        public Guid TransactionId { get; set; }
        public Transaction Transaction { get; set; }
    }
}
