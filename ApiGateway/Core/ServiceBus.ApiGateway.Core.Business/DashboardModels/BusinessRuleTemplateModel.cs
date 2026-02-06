using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class BusinessRuleTemplateModel
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public RuleTemplateTypeDTO RuleType { get; set; }
        public bool IsActive{ get; set; }
        public bool WebServiceAccess { get; set; }
    }
}
