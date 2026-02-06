using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.Interfaces;

namespace ServiceBus.ApiGateway.Infra.BusinessRuleEngine.Output
{
    public interface IBusinessRuleEngineOutput: IBusinessRuleEngine
    {
        RuleEngineOutputModel Calculate(RequestResponseModel requestResponse);
    }
}
