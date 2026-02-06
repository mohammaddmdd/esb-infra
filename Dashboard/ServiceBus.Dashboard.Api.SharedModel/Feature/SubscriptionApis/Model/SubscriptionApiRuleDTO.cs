using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApis.Model
{
    public class SubscriptionApiRuleDTO
    {
        public int Id { get; set; }
        public int? CallsCount { get; set; }
        public RulePeriodType PeriodType { get; set; }
    }
}
