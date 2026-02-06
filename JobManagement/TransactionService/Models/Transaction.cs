using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;


namespace TransactionService.Models
{
    public class Transaction
    {
        [Key]
        public int Id { get; set; }
        public string TransactionId { get; set; }
        public int ClientId { get; set; }
        public short State { get; set; }
        //public List<CoreTransaction> CoreTransactions { get; set; }
        //public List<ArdTransaction> ArdTransactions { get; set; }
        //public List<CancelTransaction> CancelTransactions { get; set; }
        public DateTime TransactionDate { get; set; }
    }
}
