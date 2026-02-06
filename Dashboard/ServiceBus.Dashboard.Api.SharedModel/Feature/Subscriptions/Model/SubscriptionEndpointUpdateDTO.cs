using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model
{
    public class SubscriptionEndpointUpdateDTO
    {
        public int SubscriptionEndpointId { get; set; }
        public bool IsActive { get; set; }
        public int Order { get; set; }
        public int Weight { get; set; }
    }
}