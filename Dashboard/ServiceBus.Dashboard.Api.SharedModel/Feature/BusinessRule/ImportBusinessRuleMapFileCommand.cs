using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule
{
    public class ImportBusinessRuleMapFileCommand
    {
        [Required(ErrorMessage = "ValueIsRequied")]
        [Display(Name = "file")]
        public IFormFile File { get; set; }
        public string ModuleApiId { get; set; }
        public string SubscriptionApiId { get; set; }
    }
}
