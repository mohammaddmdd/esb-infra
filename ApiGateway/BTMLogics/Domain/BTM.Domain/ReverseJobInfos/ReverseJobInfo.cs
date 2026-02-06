using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using BTM.Domain.Transactions;

namespace BTM.Domain.ReverseJobInfos
{
    public class ReverseJobInfo
    {
        public DateTime InsertDate { get; set; } = DateTime.Now;

        [Key]
        public int Id { get; set; }
        public string TransactionId { get; set; }
        [ForeignKey("TransactionId")]
        public virtual Transaction Transaction { get; set; }
        public int RetryCount { get; set; }
        public DateTime CreateDateTime { get; set; }
        public int? ModuleId { get; set; }
        public int? ModuleApiId { get; set; }
        public string EsbRequestZone { get; set; }
        public string RequestUrl { get; set; }
        public string RequestId { get; set; }
        public DateTime? ExpirationMessageDateTime { get; set; }
        public string AccessToken { get; set; }

    }
}
