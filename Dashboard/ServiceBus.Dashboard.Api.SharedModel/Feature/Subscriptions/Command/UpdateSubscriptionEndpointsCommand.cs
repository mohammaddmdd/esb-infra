using ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Command
{
    public class UpdateSubscriptionEndpointsCommand
    {
        public UpdateSubscriptionEndpointsCommand()
        {
            AddSubscriptionEndpoints = new List<SubscriptionEndpointAddDTO>();
            UpdateSubscriptionEndpoints = new List<SubscriptionEndpointUpdateDTO>();
        }

        public List<SubscriptionEndpointAddDTO> AddSubscriptionEndpoints { get; set; }
        public List<SubscriptionEndpointUpdateDTO> UpdateSubscriptionEndpoints { get; set; }
    }
}