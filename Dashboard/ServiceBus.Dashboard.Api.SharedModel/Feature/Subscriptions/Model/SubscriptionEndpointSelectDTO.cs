using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model
{

    public class SubscriptionEndpointSelectDTO
    {
        public SubscriptionEndpointDTO SubscriptionEndpoint { get; set; }
        public ModuleEndpointDTO ModuleEndpoint { get; set; }
    }
}
