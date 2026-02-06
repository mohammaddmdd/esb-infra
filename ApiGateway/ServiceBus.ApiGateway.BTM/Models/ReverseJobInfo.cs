using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class ReverseJobInfo:BaseModel
    {
        [Key]
        public int Id { get; set; }
        public string TransactionId { get; set; }
        [ForeignKey("TransactionId")]
        public virtual Transaction Transaction { get; set; }
        public int RetryCount { get; set; }
        public DateTime CreateDateTime { get; set; }
        public Nullable<int> ModuleId { get; set; }
        public Nullable<int> ModuleApiId { get; set; }
        public string EsbRequestZone { get; set; }
        public string RequestUrl { get; set; }
        public string RequestId { get; set; }
    }
}
