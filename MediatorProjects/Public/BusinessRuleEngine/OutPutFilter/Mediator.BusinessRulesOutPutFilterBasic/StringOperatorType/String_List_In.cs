
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class String_List_In : IDoCheck
    {
        public void DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem)
        {
            CheckMethods.DoCheckInList(item, errorItem, CheckMethods.StringName);
        }

    }
}