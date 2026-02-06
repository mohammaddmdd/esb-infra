using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ServiceBus.ApiGateway.BTM.Domain._0_Shared;

namespace BTM.Domain.IssueTransactions
{
    public class IssueTransactionDetail : BaseModel
    {
        [Key]
        public int Id { get; set; }
        public bool IsDeptor { get; set; }
        public string AccountNumber { get; set; }
        public string BranchCode { get; set; }
        public long Amount { get; set; }
        public string Comment { get; set; }
        public string DocumentItemType { get; set; }
        public string BillNumber { get; set; }
        public int IssueTransactionId { get; set; }
        [ForeignKey("IssueTransactionId")]
        public virtual IssueTransaction IssueTransaction { get; set; }
        public DateTime? BaseDateTime { get; set; }
    }
}

