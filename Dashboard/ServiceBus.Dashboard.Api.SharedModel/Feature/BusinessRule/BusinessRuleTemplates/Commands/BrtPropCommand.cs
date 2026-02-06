using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Commands
{
    public class BrtPropCommand
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        public Guid BrtId { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        public Guid PropTypeId { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(50, ErrorMessage = "MaxLength")]
        [Display(Name = "PropName")]
        public string PropName { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        [StringLength(50, ErrorMessage = "MaxLength")]
        [Display(Name = "PropTitle")]
        public string PropTitle { get; set; }
    }
}
