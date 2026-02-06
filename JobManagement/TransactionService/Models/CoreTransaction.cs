using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace TransactionService.Models
{
    public class CoreTransaction
    {
        [Key]
        public int Id { get; set; }
        public int RsCode { get; set; }
        public string TransactionCode { get; set; }
        public long CurrentAmount { get; set; }

        [MaxLength(50)]
        public string TransactionId { get; set; }
        //public Guid TransactionId { get; set; }
        //public Transaction Transaction { get; set; }

    }
}
