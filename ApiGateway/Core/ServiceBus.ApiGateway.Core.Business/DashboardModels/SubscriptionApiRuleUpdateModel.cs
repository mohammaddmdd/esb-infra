using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class SubscriptionApiRuleUpdateModel
    {
        public int Id { get; set; }
        public int? CallsCount { get; set; }
        public RulePeriodType PeriodType { get; set; }
        public EntityStatus EntityStatus { get; set; }
    }
}
