using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Models
{
    public class BusinessRuleMapDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string BrtTitle { get; set; }
        public string BrtRuleTypeText { get; set; }
        public int? ApiId { get; set; }
        public int? SubApiId { get; set; }
        public Guid BrtId { get; set; }
        public Guid BrId { get; set; }
        public bool IsOriginal { get; set; }
        public bool IsActive { get; set; }
        public string GeneralError { get; set; }
        public int ErrorStatusCode { get; set; }
        public string ErrorContentType { get; set; }
        public string ModuleId { get; set; }
        public string SubscriptionId { get; set; }
        public string ModuleName { get; set; }
        public string ApiName { get; set; }
        public string ApiUrl { get; set; }
        public string ProductionId { get; set; }
        public string? CustomerName { get; set; }
        public string? ClientName { get; set; }
        public bool WebServiceAccess { get; set; }
    }

    public class BusinessRuleByMapId
    {
        public Guid Id { get; set; }
        public ApiGateway.Core.Business.Entities.BusinessRule BusinessRule { get; set; }
    }
}
