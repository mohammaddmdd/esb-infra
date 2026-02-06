using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.Interfaces;

namespace ServiceBus.ApiGateway.Infra.BusinessRuleEngine.OutPutFilter
{
    public interface IBusinessRuleEngineOutPutFilter : IBusinessRuleEngine
    {
        (bool IsSuccess, IEnumerable<RuleEngineOutPutFilterModel> OutPutFilterList, ResponseMessage FailedResponse) Calculate(RequestResponseModel requestResponse);

    }
}