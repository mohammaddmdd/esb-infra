
using ServiceBus.ApiGateway.Core.Business.Entities;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.Dashboard.Feature.BusinessRule.BusinessRuleTemplates.Models
{
    public class BrtPropDTO
    {
        public Guid Id { get; set; }
        public Guid BrtId { get; set; }
        public Guid PropTypeId { get; set; }
        public string PropName{ get; set; }
        public string PropTitle { get; set; }
        public BusinessRuleTemplatePropTypeDTO PropType { get; set; }

    }

    public class BusinessRuleTemplatePropTypeDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
    }
}