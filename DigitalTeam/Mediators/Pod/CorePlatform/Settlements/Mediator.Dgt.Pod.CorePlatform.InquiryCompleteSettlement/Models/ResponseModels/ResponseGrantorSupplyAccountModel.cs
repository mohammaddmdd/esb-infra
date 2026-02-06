using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.InquiryCompleteSettlement.Models.ResponseModels
{
    public class ResponseGrantorSupplyAccount
    {
        [JsonProperty("grantorSupplyAmounts")]
        public List<ResponseGrantorSupplyAmount> GrantorSupplyAmounts { get; set; }

        [JsonProperty("hasMore")]
        public bool? HasMore { get; set; }
    }
}