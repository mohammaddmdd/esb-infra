using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.ComponentModel.DataAnnotations;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Commands
{
    public class BrtPropTypeMapCommand
    {
		public Guid Id { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        public Guid PropTypeId { get; set; }
        [Required(ErrorMessage = "ValueIsRequied")]
        public Guid BrtId { get; set; }
    }
}
