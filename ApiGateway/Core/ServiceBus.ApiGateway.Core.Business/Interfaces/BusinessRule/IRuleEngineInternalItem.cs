using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule
{
    public interface IRuleEngineInternalItem: IRuleEngineItem
    {
        List<string> ExpectedValues { get; set; }
        string OperatorName { get; set; }
        string OperatorTypeName { get; set; }
        BusinessRuleTemplateInputType? OperatorInputType { get; set; }
    }
}
