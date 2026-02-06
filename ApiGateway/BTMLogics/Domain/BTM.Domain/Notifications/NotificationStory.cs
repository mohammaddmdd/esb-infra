using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace BTM.Domain.Notifications
{
    public class NotificationStory : BaseModel
    {
        [Key]

        public int Id { get; set; }
        public string TransactionId { get; set; }
        public NotificationKind NotifKind { get; set; }
        public string RequestBody { get; set; }
        public string ResponseBody { get; set; }
        public int RetryCount { get; set; }
        public ActiveMqQueueName? RequestZone { get; set; }
        public string DestinationZone { get; set; }
        public DateTime CreateDateTime { get; set; }
        public DateTime? ActivationDateTime { get; set; }
        public string RequestId { get; set; }
        public DateTime? BaseDateTime { get; set; }
    }
}
