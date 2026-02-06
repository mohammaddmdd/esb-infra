using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.BTM.Models
{
    public class Notification : BaseModel
    {
        [Key]
        public string Id { get; set; }
        public NotificationKind NotifKind { get; set; }
        public string Body { get; set; }
        public int RetryCount { get; set; }
        public ActiveMqQueueName RequestZone { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string RequestId { get; set; }
        public Nullable<DateTime> ActivationDateTime { get; set; }
        public Nullable<DateTime> BaseDateTime { get; set; }
    }
}
