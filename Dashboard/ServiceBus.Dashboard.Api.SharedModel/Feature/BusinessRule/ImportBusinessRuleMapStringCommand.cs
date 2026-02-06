using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule
{
    public class ImportBusinessRuleMapStringCommand
    {
        public string Content { get; set; }
        public string ModuleApiId { get; set; }
        public string SubscriptionApiId { get; set; }
    }
}
