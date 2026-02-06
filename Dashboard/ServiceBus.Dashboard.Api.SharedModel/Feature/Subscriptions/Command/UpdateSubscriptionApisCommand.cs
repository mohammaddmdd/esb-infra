using ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Command
{
    public class UpdateSubscriptionApisCommand
    {
        public UpdateSubscriptionApisCommand()
        {
            AddSubscriptionApis = new List<SubscriptionApiAddDTO>();
            UpdateSubscriptionApis = new List<SubscriptionApiUpdateDTO>();
        }

        public List<SubscriptionApiAddDTO> AddSubscriptionApis { get; set; }
        public List<SubscriptionApiUpdateDTO> UpdateSubscriptionApis { get; set; }
    }
}