using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace BTM.Domain.PodTransferMoneyTransactions
{
    public class PodTransferMoneyTransactionExtraInfo : BaseModel
    {
        [Key]
        public int Id { get; set; }

        public string TransactionType { get; set; }

        public string SourceIban { get; set; }

        public string DestinationIban { get; set; }

        public string ReceiverFullName { get; set; }

        public string DocumentItemRelateBranchCode { get; set; }

        public string DocumentItemRelateBranchName { get; set; }

        public string ReferenceNumber { get; set; }

        public string FirstName { get; set; }

        public string LastName { get; set; }

        public string SenderFullName { get; set; }

        public int? DetailTypeId { get; set; }

        public string DetailType { get; set; }

        public string SenderFirstName { get; set; }

        public string SenderLastName { get; set; }

        public string PaymentBillNumber { get; set; }

        public int? IsCash { get; set; }

        public string RequestNationalCode { get; set; }

        public int PodTransferMoneyTransactionId { get; set; }

        [ForeignKey("PodTransferMoneyTransactionId")]
        public virtual PodTransferMoneyTransaction PodTransferMoneyTransaction { get; set; }

        public DateTime? BaseDateTime { get; set; }

        public string TransactionId { get; set; }
    }
}
