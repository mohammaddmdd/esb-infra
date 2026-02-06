using Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResponseModels;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models.ResultModels
{
    public class ResultGrantorSupplyAccount
    {
        public List<ResultGrantorSupplyAmount> GrantorSupplyAmounts { get; set; }

        public bool? HasMore { get; set; }

        public static ResultGrantorSupplyAccount Create(ResponseGrantorSupplyAccount data)
        {
            if (data == null)
                return null;

            return new ResultGrantorSupplyAccount()
            {
                GrantorSupplyAmounts = data.GrantorSupplyAmounts?.Select(ResultGrantorSupplyAmount.Create).ToList(),
                HasMore = data.HasMore
            };
        }
    }
}