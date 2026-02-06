using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Commands
{
    public class BusinessRuleOutputCommand
    {
        public Guid Id { get; set; }
        public Guid BrId { get; set; }
        //[Required(ErrorMessage = "فیلد های مورد نظر را تعیین نمایید")]
        public string Items { get; set; }
        public bool IsBlackList { get; set; }
        public int ModuleApiId { get; set; }
        public int SubscriptionApiId { get; set; }
    }
}
