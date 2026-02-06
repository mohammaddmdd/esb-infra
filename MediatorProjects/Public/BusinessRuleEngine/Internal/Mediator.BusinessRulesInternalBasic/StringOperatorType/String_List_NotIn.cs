
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.BusinessRulesInternalBasic
{
    internal class String_List_NotIn : IDoCheck
    {
        public void DoCheck(IRuleEngineInternalBasicMediatorModel item, List<object> errorItem)
        {
            CheckMethods.DoCheckNotInList(item, errorItem, CheckMethods.StringName);

        }

    }
}