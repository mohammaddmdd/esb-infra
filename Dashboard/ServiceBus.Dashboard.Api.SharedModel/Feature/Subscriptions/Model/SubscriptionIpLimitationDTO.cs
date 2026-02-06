using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model
{
    public class SubscriptionIpLimitationDTO
    {
        public int SubscriptionIpLimitationId { get; set; }
        public string FromIpAddress { get; set; }
        public string ToIpAddress { get; set; }
    }
}