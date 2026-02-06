
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;

namespace Mediator.BusinessRulesInternalBasic
{
    internal interface IDoCheck
    {
        void DoCheck(IRuleEngineInternalBasicMediatorModel item, List<object> errorItem);
    }
}