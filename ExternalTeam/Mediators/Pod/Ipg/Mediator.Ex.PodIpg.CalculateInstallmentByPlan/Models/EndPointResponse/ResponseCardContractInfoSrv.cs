using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseCardContractInfoSrv
    {
        [JsonProperty("cardCommissionRate")]
        public decimal? CardCommissionRate { get; set; }
        [JsonProperty("cardSubscriptionAmount")]
        public decimal? CardSubscriptionAmount { get; set; }
        [JsonProperty("cashCardCommission")]
        public decimal? CashCardCommission { get; set; }
        [JsonProperty("cashCardCommissionPayer")]
        public ResponseDestUser CashCardCommissionPayer { get; set; }
        [JsonProperty("cashCardGroup")]
        public string CashCardGroup { get; set; }
        [JsonProperty("contractRelatedUser")]
        public ResponseDestUser ContractRelatedUser { get; set; }
    }
}
