
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class String_List_NotIn : IDoCheck
    {
        public void DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem)
        {
            CheckMethods.DoCheckNotInList(item, errorItem, CheckMethods.StringName);

        }

    }
}