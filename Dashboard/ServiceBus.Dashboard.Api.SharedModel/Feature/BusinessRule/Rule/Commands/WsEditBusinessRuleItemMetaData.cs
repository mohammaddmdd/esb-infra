using System;

namespace ServiceBus.Dashboard.Api.SharedModel.Feature.BusinessRule.Rule.Commands
{
    public class WsEditBusinessRuleItemMetaDataCommand 
    {
        public Guid ItemId{ get; set; }
        public string ExpectedValue { get; set; }

    }
}
