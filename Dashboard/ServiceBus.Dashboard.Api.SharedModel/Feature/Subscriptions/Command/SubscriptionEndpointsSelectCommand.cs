using ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model;
using System;
using System.Collections.Generic;
using System.Text;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Command
{
    public class SubscriptionEndpointsSelectCommand : SubscriptionEndpointUpdateDTO
    {
        public int ModuleEndpointId { get; set; }
    }
}
