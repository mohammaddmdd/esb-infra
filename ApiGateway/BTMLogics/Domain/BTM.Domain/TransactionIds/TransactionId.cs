using System;
using System.ComponentModel.DataAnnotations;

namespace BTM.Domain.TransactionIds
{
    public class TransactionId
    {
        [Key]
        public string Id { get; set; }

        public DateTime InsertDate { get; set; } = DateTime.Now;
    }
}
