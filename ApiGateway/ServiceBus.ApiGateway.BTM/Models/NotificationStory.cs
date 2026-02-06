using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class NotificationStory: BaseModel
    {
        [Key]
        
        public int Id { get; set; }
        public string TransactionId { get; set; }
        public NotificationKind NotifKind { get; set; }
        public string RequestBody { get; set; }
        public string ResponseBody { get; set; }
        public int RetryCount { get; set; }
        public ActiveMqQueueName RequestZone { get; set; }
        public DateTime CreateDateTime { get; set; }
        public Nullable<DateTime> ActivationDateTime { get; set; }
        public string RequestId { get; set; }
        public Nullable<DateTime> BaseDateTime { get; set; }
    }
}
