using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Commands
{
    public class BusinessRuleTemplateCommand
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "وارد کردن نام صف اجباری است")]
        [StringLength(50, ErrorMessage = "حداکثر تعداد کاراکتر 50 میباشد")]
        [MinLength(1, ErrorMessage = "حداقل تعداد کاراکتر 1 میباشد")]
        [Display(Name = "عنوان")]
        public string Title { get; set; }

        public RuleTemplateTypeDTO RuleType { get; set; }

        public bool IsActive { get; set; }

        public bool WebServiceAccess { get; set; }
    }
}
