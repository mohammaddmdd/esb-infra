
using ServiceBus.ApiGateway.Core.Business.Interfaces.BusinessRule;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.BusinessRulesOutPutFilterBasic
{
    internal class String_List_AmongValidAccount : IDoCheck
    {
        string validAccounts;
        public String_List_AmongValidAccount(string validAccounts)
        {
            this.validAccounts = validAccounts;
        }

        public void DoCheck(IRuleEngineOutPutFilterBasicMediatorModel item, List<object> errorItem)
        {
            var validAccountAndItems = new List<string>();
            if (!string.IsNullOrEmpty(validAccounts) && validAccounts.Split(',').Count() > 0)
                validAccountAndItems.AddRange(validAccounts.Split(','));
            if (item.ExpectedValues != null && item.ExpectedValues.ToList().Count > 0)
                validAccountAndItems.AddRange(item.ExpectedValues.ToList());
            foreach (var itemValue in item.Values)
            {
                if (validAccountAndItems?.Count() > 0 &&
                    !validAccountAndItems.Any(x => x.Trim() == itemValue.ToString())
                    )
                    errorItem.Add(item.SpecificError);
            }

        }

    }
}