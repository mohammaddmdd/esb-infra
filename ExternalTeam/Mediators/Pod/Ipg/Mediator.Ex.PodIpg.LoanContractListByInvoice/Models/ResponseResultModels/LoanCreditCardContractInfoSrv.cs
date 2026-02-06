using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanContractListByInvoice.Models.ResponseResultModels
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
        public CashCardCommissionPayerUserSrv CashCardCommissionPayer { get; set; }
        [JsonProperty("cashCardGroup")]
        public string CashCardGroup { get; set; }
        [JsonProperty("contractRelatedUser")]
        public ContractRelatedUserUserSrv ContractRelatedUser { get; set; }
    }
}