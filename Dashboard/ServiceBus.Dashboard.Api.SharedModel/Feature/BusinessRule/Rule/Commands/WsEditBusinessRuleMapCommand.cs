using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Commands
{
    public class WsEditBusinessRuleMapCommand
    {
        public Guid RuleId { get; set; }
        public string Title { get; set; }
        public bool IsActive { get; set; }
        public string GeneralError { get; set; }
        public int ErrorStatusCode { get; set; }
        public string SpecialError { get; set; }
    }
}
