using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Commands
{
    public class BrtPropOperatorCommand
    {
        public Guid Id { get; set; }

        [Required(ErrorMessage = "مقدار اجباری است")]
        public Guid PropTypeId { get; set; }

        [Required(ErrorMessage = "مقدار اجباری است")]
        public BusinessRuleTemplateInputType InputType { get; set; }

        [Required(ErrorMessage = "مقدار اجباری است")]
        [StringLength(50, ErrorMessage = "حداکثر طول")]
        [Display(Name = "Name")]
        public string Name { get; set; }

        [Required(ErrorMessage = "مقدار اجباری است")]
        [StringLength(50, ErrorMessage = "حداکثر طول")]
        [Display(Name = "Title")]
        public string Title { get; set; }
    }
}