using ServiceBus.ApiGateway.Core.Business.Enums;
using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Commands
{
    public class WsEditBusinessRuleItemCommand 
    {
        public Guid ItemId { get; set; }
        public Guid? OperatorId { get; set; }
        public InputPlace InputPlace { get; set; }
        public string InputSelectorString { get; set; }
        public string SpecificError { get; set; }
        public int? ErrorStatusCode { get; set; }
        public string ExpectedValue { get; set; }
        public bool IsMandetory { get; set; }
        public bool IsActive { get; set; }

    }
}
