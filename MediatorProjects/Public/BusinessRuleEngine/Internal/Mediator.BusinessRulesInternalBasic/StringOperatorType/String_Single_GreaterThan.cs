
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;

namespace Mediator.BusinessRulesInternalBasic
{
    internal class String_Single_GreaterThan : IDoCheck
    {
        public void DoCheck(IRuleEngineInternalBasicMediatorModel item, List<object> errorItem)
        {
            CheckMethods.DoCheckGreaterThan(item, errorItem, CheckMethods.StringName);
        }
    }
}