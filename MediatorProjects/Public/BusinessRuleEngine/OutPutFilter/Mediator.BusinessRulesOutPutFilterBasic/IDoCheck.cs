
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal interface IDoCheck
    {
        void DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem);
    }
}