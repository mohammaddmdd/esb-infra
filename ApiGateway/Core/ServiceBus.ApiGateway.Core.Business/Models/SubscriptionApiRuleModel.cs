using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using ServiceBus.ApiGateway.Core.Business.Entities;

namespace ServiceBus.ApiGateway.Core.Business.Models
{
    public record SubscriptionApiRuleModel
    {
        public int? CallsCount { get; set; }
        public RulePeriodType PeriodType { get; set; }

        public static SubscriptionApiRuleModel Set(SubscriptionApiRule model)
        {
            if (model == null)
                return null;
            return new SubscriptionApiRuleModel
            {
                CallsCount = model.CallsCount,
                PeriodType = model.PeriodType
            };
        }
    }
}
