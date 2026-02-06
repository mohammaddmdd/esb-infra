using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class IssueTransactionDetail: BaseModel
    {
        [Key]
        public int Id { get; set; }
        public bool IsDeptor { get; set; }
        public string AccountNumber { get; set; }
        public string BranchCode { get; set; }
        public long Amount { get; set; }
        public string Comment { get; set; }
        public string DocumentItemType { get; set; }
        public int IssueTransactionId { get; set; }
        [ForeignKey("IssueTransactionId")]
        public virtual IssueTransaction IssueTransaction { get; set; }
        public Nullable<DateTime> BaseDateTime { get; set; }

    }
}
