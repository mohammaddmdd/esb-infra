using Mediator.Ex.Pod.PodAccountBalance.Models.ResultModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Pod.PodAccountBalance.Models.ResponseModels
{
    public class ResponseGrantorSupplyAccount
    {
        [JsonProperty("grantorSupplyAmounts")]
        public List<ResultGrantorSupplyAmount> GrantorSupplyAmounts { get; set; }

        [JsonProperty("hasMore")]
        public bool? HasMore { get; set; }
    }
}
