
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class Double_Single_GreaterThan : IDoCheck
    {
        public void DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem)
        {
            CheckMethods.DoCheckGreaterThan(item, errorItem, CheckMethods.DoubleName);
        }
    }
}