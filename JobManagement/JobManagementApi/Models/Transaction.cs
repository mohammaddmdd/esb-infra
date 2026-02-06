using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;


namespace JobManagementApi.Models
{
    public class Transaction
    {
        [Key]
        public Guid TransactionId { get; set; }
        public int ClientId { get; set; }
        public short State { get; set; }
        public ICollection<CoreTransaction> CoreTransactions { get; set; }
        public ICollection<ArdTransaction> ArdTransactions { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
