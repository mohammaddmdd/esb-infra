using ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Command
{
    public class UpdateSubscriptionIpLimitationsUpdateCommand
    {
        public UpdateSubscriptionIpLimitationsUpdateCommand()
        {
            AddedIpLimitations = new List<SubscriptionIpLimitationAddDTO>();
            ModifiedIpLimitations = new List<SubscriptionIpLimitationUpdateDTO>();
            DeletedIpLimitationIds = new List<int>();
        }

        public List<SubscriptionIpLimitationAddDTO> AddedIpLimitations { get; set; }
        public List<SubscriptionIpLimitationUpdateDTO> ModifiedIpLimitations { get; set; }
        public List<int> DeletedIpLimitationIds { get; set; }
    }
}