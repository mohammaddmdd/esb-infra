
using ServiceBus.ApiGateway.Core.Business.DashboardModels;
using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.BusinessRuleTemplates.Models
{
    public class BusinessRuleTemplateDTO
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public RuleTemplateTypeDTO RuleType { get; set; }
        public bool IsActive { get; set; }
        public bool WebServiceAccess { get; set; }

    }
}