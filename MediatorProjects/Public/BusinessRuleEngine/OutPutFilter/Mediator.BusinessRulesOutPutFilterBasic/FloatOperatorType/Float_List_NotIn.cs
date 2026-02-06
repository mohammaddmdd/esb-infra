
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class Float_List_NotIn : IDoCheck
    {
        public void DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem)
        {
            CheckMethods.DoCheckNotInList(item, errorItem, CheckMethods.FloatName);
        }

    }
}