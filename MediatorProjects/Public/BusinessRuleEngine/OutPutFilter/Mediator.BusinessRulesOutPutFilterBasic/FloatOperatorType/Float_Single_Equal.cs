
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;


namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class Float_Single_Equal : IDoCheck
    {
        public void DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem)
        {
            CheckMethods.DoCheckEqual(item, errorItem, CheckMethods.FloatName);
        }

    }
}