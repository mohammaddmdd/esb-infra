using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponsePreSettlements
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("paidInstallmentCount")]
        public long? PaidInstallmentCount { get; set; }
        [JsonProperty("amount")]
        public long? Amount { get; set; }
        [JsonProperty("interestAmount")]
        public long? InterestAmount { get; set; }
        [JsonProperty("commissionAmount")]
        public long? CommissionAmount { get; set; }
        [JsonProperty("preSettlementId")]
        public long? PreSettlementId { get; set; }
    }
}
