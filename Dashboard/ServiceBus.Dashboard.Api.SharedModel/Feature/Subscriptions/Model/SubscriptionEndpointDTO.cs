using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model
{

    public class SubscriptionEndpointDTO
    {
        public int SubscriptionEndpointId { get; set; }
        public int Order { get; set; }
        public int Weight { get; set; }
        public bool IsActive { get; set; }
    }
}
