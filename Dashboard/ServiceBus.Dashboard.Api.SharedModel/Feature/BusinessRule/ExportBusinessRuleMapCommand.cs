using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule
{
    public class ExportBusinessRuleMapCommand
    {
        public List<string> BusinessRuleMapIds { get; set; } 
        public string ModuleApiId { get; set; }
        public string SubscriptionApiId { get; set; }
    }
}
