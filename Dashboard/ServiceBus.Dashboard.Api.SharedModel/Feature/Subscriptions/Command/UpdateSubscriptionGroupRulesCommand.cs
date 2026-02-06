using ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApis.Command;
using ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.Subscriptions.Command
{
    public class UpdateSubscriptionGroupRulesCommand
    {
        public UpdateSubscriptionGroupRulesCommand()
        {
            UpdateSubscriptionApiRule = new List<UpdateSubscriptionApiRuleCommand>();
        }

        public List<UpdateSubscriptionApiRuleCommand> UpdateSubscriptionApiRule { get; set; }
        public bool IsOverride { get; set; }
    }
}