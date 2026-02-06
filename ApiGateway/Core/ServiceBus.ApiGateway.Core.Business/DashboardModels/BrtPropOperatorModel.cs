using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.ApiGateway.Core.Business.DashboardModels
{
    public class BrtPropOperatorModel
    {
        public Guid Id { get; set; }
        public Guid PropTypeId { get; set; }
        public BusinessRuleTemplateInputType InputType { get; set; }
        public string Name { get; set; }
        public string Title { get; set; }
    }
}
