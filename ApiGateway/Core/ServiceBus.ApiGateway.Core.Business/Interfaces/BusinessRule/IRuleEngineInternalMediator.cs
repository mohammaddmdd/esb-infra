using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule
{

    public interface IRuleEngineInternalMediator
    {
        RuleEngineBasicMediatorModel Common { get; set; }
        List<RuleEngineInternalBasicMediatorModel> Items { get; set; }
    }

    public interface IRuleEngineInternalBasicMediatorModel
    {
        string SpecificError { get; set; }
        int? ErrorStatusCode { get; set; }
        List<string> ExpectedValues { get; set; }
        string OperatorName { get; set; }
        string OperatorTypeName { get; set; }
        BusinessRuleTemplateInputType? OperatorInputType { get; set; }
        List<object> Values { get; set; }
    }
}
