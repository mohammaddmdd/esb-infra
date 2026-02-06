using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace TransactionService.Models
{
    public class ReverseJobInfo
    {
        [Key]
        public int Id { get; set; }        
        public int RetryCount { get; set; }

        [MaxLength(50)]
        public string TransactionId { get; set; }
    }
}
