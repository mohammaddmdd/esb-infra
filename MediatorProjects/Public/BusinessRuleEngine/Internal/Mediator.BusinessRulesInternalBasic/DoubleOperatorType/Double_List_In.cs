
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;

namespace Mediator.BusinessRulesInternalBasic
{
    internal class Double_List_In : IDoCheck
    {
        public void DoCheck(IRuleEngineInternalBasicMediatorModel item, List<object> errorItem)
        {
            CheckMethods.DoCheckInList(item, errorItem, CheckMethods.DoubleName);
        }

    }
}