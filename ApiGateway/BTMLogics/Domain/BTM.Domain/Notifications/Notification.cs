using ServiceBus.ApiGateway.BTM.Domain._0_Shared;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace BTM.Domain.Notifications
{
    public class Notification : BaseModel
    {
        //[Key]
        public string Id { get; set; }
        //[Key]
        public NotificationKind NotifKind { get; set; }
        public string Body { get; set; }
        public int RetryCount { get; set; }
        public ActiveMqQueueName? RequestZone { get; set; }
        public string DestinationZone { get; set; }
        public DateTime CreateDateTime { get; set; }
        public string RequestId { get; set; }
        public DateTime? ActivationDateTime { get; set; }
        public DateTime? BaseDateTime { get; set; }
        public DateTime? ExpirationMessageDateTime { get; set; }
        public string EndPointAddress { get; set; }

    }
}
