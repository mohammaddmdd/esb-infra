using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Enums;
using ServiceBus.ApiGateway.Core.Business.Models;

namespace ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule
{

    public interface IRuleEngineOutPutFilterMediator
    {
        RuleEngineBasicMediatorModel Common { get; set; }
        List<RuleEngineOutPutFilterBasicMediatorModel> Items { get; set; }
    }

    public interface IRuleEngineOutPutFilterBasicMediatorModel
    {
        string SpecificError { get; set; }
        int? ErrorStatusCode { get; set; }
        List<string> ExpectedValues { get; set; }
        string OperatorName { get; set; }
        string OperatorTypeName { get; set; }
        BusinessRuleTemplateInputType? OperatorInputType { get; set; }
        List<object> Values { get; set; }
        string InputSelectorString { get; set; }
        string DeletePath { get; set; }
    }
}
