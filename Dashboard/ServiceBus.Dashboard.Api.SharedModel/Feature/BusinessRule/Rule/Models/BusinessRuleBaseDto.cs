using ServiceBus.ApiGateway.Core.Business.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Models
{
    public class BusinessRuleBaseDTO
    {
        public Guid BrmId { get; set; }
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string BrtTitle { get; set; }
        public string BrtRuleTypeText { get; set; }
        public RuleTemplateType BrtRuleTypeText_V2 { get; set; }
        public int? ApiId { get; set; }
        public int? SubApiId { get; set; }
        public Guid BrtId { get; set; }
        public bool IsActive { get; set; }
        public string GeneralError { get; set; }
        public int ErrorStatusCode { get; set; }
        public string SpecialError { get; set; }
        public bool WebServiceAccess { get; set; }
    }
}
