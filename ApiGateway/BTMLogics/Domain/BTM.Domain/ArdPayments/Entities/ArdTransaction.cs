using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BTM.Domain.Transactions;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace BTM.Domain.ArdPayments.Entities
{
    public class ArdTransaction
    {
        public string SourceAccountNumber { get; set; }
        public string TokenId { get; set; }
        public string DocNumber { get; set; }
        public long TotalAmount { get; set; }
        public string PaymentId { get; set; }
        public string SecondPaymentId { get; set; }
        public string DestinationTransferInfoList { get; set; }
        public string EscrowAccountNumber { get; set; }
        public string SecondDocNumber { get; set; }
        public string ErrorCode { get; set; }
        public string TransactionCode { get; set; }
        public string BillSerialNumber { get; set; }
        public string SecondaryBillSerialNumber { get; set; }
        public int Version { get; set; }
        public ArdInvoiceTransferState State { get; set; }
        public DateTime InsertDate { get; set; } = DateTime.Now;
        [Key]
        public int Id { get; set; }
        public string TransactionId { get; set; }
        public bool IsSuccess { get; set; }

        [ForeignKey("TransactionId")]
        public virtual Transaction Transaction { get; set; }
        public TransactionKind TransactionType { get; set; }
        public ActiveMqQueueName? RequestZone { get; set; }
        public string DestinationZone { get; set; }
        public int RsCode { get; set; } = 0;
        public string Message { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string RequestId { get; set; }
        public DateTime? BaseDateTime { get; set; }
        public int FlowIndex { get; set; }
        public virtual List<ArdTransactionItem> ArdTransactionItems { get; set; }
        public string EndPointAddress { get; set; }
    }
}
