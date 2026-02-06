
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System;
using System.Collections.Generic;

namespace Mediator.BusinessRulesInternalBasic
{
    internal class DateTime_Single_LessThan : IDoCheck
    {
        public void DoCheck(IRuleEngineInternalBasicMediatorModel item, List<object> errorItem)
        {
            CheckMethods.DoCheckLessThan(item, errorItem, CheckMethods.DateTimeName);
        }

    }
}