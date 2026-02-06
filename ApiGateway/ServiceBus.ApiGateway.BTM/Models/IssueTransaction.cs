using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class IssueTransaction:BaseTransactionModel
    {
        public string SourceAccountNumber { get; set; }
        public string DocNumber { get; set; }
        public long TotalAmount { get; set; }
        public string PaymentId { get; set; }
        public string SecondPaymentId { get; set; }
        public string DestinationTransferInfoList { get; set; }
        public string SecondDocNumber { get; set; }
        public string TransactionCode { get; set; }
        public string BillSerialNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public string Branch { get; set; }
        public string ErrorCode { get; set; }

        public virtual List<IssueTransactionDetail> IssueTransactionDetails { get; set; }

    }
}
