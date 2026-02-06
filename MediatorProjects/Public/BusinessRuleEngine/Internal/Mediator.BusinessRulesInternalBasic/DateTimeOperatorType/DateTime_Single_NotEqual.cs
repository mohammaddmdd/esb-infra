
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System;
using System.Collections.Generic;

namespace Mediator.BusinessRulesInternalBasic
{
    internal class DateTime_Single_NotEqual : IDoCheck
    {
        public void DoCheck(IRuleEngineInternalBasicMediatorModel item, List<object> errorItem)
        {
            CheckMethods.DoCheckNotEqual(item, errorItem, CheckMethods.DateTimeName);
        }

    }
}