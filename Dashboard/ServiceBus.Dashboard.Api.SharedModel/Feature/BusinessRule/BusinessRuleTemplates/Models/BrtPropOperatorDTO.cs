using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.Dashboard.Feature.BusinessRule.BusinessRuleTemplates.Models;
using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Models
{
    public class BrtPropOperatorDTO
    {
        public Guid Id { get; set; }

        public Guid PropTypeId { get; set; }

        public BusinessRuleTemplateInputType InputType { get; set; }

        public string Name { get; set; }

        public string Title { get; set; }

        public BusinessRuleTemplatePropTypeDTO PropType { get; set; }

        public string PropTypeName { get; set; }
    }
}