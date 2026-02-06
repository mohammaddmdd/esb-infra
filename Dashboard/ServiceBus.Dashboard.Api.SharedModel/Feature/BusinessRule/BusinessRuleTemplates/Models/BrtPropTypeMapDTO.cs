
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Models;
using System;

namespace ServiceBus.Dashboard.Feature.BusinessRule.BusinessRuleTemplates.Models
{
    public class BrtPropTypeMapDTO
    {
        public Guid Id { get; set; }
        public Guid BrtId { get; set; }
        public Guid PropTypeId { get; set; }
        public BusinessRuleTemplatePropTypeDTO PropType { get; set; }
        public BusinessRuleTemplateDTO BusinessRuleTemplate { get; set; }

    }
}