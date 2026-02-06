
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.BusinessRulesInternalBasic
{
    internal class String_List_In : IDoCheck
    {
        public void DoCheck(IRuleEngineInternalBasicMediatorModel item, List<object> errorItem)
        {
            CheckMethods.DoCheckInList(item, errorItem, CheckMethods.StringName);
        }

    }
}