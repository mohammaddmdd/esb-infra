using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels
{
    public class LoanCreditCardContractInfoSrv
    {
        [JsonProperty("cardCommissionRate")]
        public decimal? CardCommissionRate { get; set; }

        [JsonProperty("cardSubscriptionAmount")]
        public decimal? CardSubscriptionAmount { get; set; }

        [JsonProperty("cashCardCommission")]
        public decimal? CashCardCommission { get; set; }

        [JsonProperty("cashCardCommissionPayer")]
        public UserSrv CashCardCommissionPayer { get; set; }

        [JsonProperty("cashCardGroup")]
        public string CashCardGroup { get; set; }

        [JsonProperty("contractRelatedUser")]
        public UserSrv ContractRelatedUser { get; set; }
    }    
}
