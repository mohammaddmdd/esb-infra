using System;
using System.Collections.Generic;
using System.Text;

namespace Mediator.Ex.Safteh.FinalizePublishRequestPromissory.Order.Models.SubModels
{
    public class NotificationInputRequest
    {
        public string Id { get; set; }
        public int NotifKind { get; set; }
        public int RetryCount { get; set; }
        public int DataKind { get; set; }
        public string Body { get; set; }
    }
}
