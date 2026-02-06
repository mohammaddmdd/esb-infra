using System;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel.DataAnnotations;

namespace JobManagementApi.Models
{
    public class CoreTransaction
    {
        [Key]
        public int Id { get; set; }
        public int RsCode { get; set; }
        public string TransactionCode { get; set; }
        public long CurrentAmount { get; set; }


        public Guid TransactionId { get; set; }
        public Transaction Transaction { get; set; }

    }
}
