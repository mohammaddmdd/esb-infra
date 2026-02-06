using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.SubscriptionApis.Command
{
    public class UpdateSubscriptionApiRuleCommand
    {
        public int Id { get; set; }
        public int? CallsCount { get; set; }
        [EnumDataType(typeof(RulePeriodType), ErrorMessage = "PeriodTypeIsNotValid")]
        public RulePeriodType PeriodType { get; set; }
        public EntityStatus EntityStatus { get; set; }
    }
}
