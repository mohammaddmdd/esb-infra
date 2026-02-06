using Mediator.Ex.Pod.PodAccountBalance.Models.ResponseModels;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.PodAccountBalance.Models.ResultModels
{
    public class ResultGrantorSupplyAccount
    {
        public List<ResultGrantorSupplyAmount> GrantorSupplyAmounts { get; set; }

        public bool? HasMore { get; set; }

        internal static ResultGrantorSupplyAccount Create(ResponseGrantorSupplyAccount data)
        {
            if (data == null) return null;
            return new ResultGrantorSupplyAccount
            {
                GrantorSupplyAmounts = ResultGrantorSupplyAmount.Create(data.GrantorSupplyAmounts),
                HasMore = data.HasMore
            };
        }
    }
}
