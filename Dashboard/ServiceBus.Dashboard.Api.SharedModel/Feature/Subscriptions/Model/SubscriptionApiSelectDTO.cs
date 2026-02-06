using ServiceBus.Dashboard.Api.SharedModel.Feature.Modules.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model
{
    public class SubscriptionApiSelectDTO
    {
        public SubscriptionApiDTO SubscriptionApi { get; set; }
        public ModuleApiDTO ModuleApi { get; set; }
    }
}
