using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Result.Models.ResultModels
{
    public class ResultGrantorSupplyAccount
    {
        public List<ResultGrantorSupplyAmount> GrantorSupplyAmounts { get; set; }

        public bool? HasMore { get; set; }
    }
}