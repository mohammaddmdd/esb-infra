using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.MessageQueue;
using ServiceBus.ApiGateway.Core.Business.Models;
using ServiceBus.ApiGateway.Infra.Interfaces;

namespace ServiceBus.ApiGateway.Infra.BusinessRuleEngine.Internal
{
    public interface IBusinessRuleEngineInternal : IBusinessRuleEngine
    {
        (bool IsSuccess, IEnumerable<RuleEngineInternalModel> InternalList, ResponseMessage FailedResponse) Calculate(RequestResponseModel requestResponse);
    }
}