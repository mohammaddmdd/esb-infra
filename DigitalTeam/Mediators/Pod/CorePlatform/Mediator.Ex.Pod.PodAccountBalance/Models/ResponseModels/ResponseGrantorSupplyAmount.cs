using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodAccountBalance.Models.ResponseModels
{
    public class ResponseGrantorSupplyAmount
    {   
        [JsonProperty("supplyUsedAmount")]
        public decimal? SupplyUsedAmount { get; set; }

        [JsonProperty("supplyBlockAmount")]
        public decimal? SupplyBlockAmount { get; set; }

        [JsonProperty("contractId")]
        public long? ContractId { get; set; }

        [JsonProperty("supplyTotalAmount")]
        public decimal? SupplyTotalAmount { get; set; }
    }
}
