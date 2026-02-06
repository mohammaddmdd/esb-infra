using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Commands
{
    public class BrtMediatorCommand
    {
        public Guid Id { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        public Guid BrtId { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        public Guid MediatorId { get; set; }
        [Required(ErrorMessage = "مقدار اجباری")]
        [Range(0, 99999, ErrorMessage = "حداقل مقدار 0 میباشد")]
        public int Step { get; set; }
    }
}
