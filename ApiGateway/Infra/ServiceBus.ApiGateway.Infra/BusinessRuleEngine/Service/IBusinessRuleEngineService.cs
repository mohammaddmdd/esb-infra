using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.Interfaces;

namespace ServiceBus.ApiGateway.Infra.BusinessRuleEngine.Service
{
    public interface IBusinessRuleEngineService : IBusinessRuleEngine
    {
        (bool IsSuccess, IEnumerable<RuleEngineServiceModel> ServiceList, ResponseMessage FailedResponse) Calculate(RequestResponseModel requestResponse);
    }
}