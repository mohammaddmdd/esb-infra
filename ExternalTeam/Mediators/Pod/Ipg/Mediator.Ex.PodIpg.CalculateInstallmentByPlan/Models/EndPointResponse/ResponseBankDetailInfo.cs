using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseBankDetailInfo
    {
        [JsonProperty("economicalSectionCode")]
        public string EconomicalSectionCode { get; set; }
        [JsonProperty("amount")]
        public long? Amount { get; set; }//Oh Oh
        [JsonProperty("duration")]
        public long? Duration { get; set; }
        [JsonProperty("specialSanctionNumber")]
        public string SpecialSanctionNumber { get; set; }
        [JsonProperty("approvalReference")]
        public string ApprovalReference { get; set; }
        [JsonProperty("sanctionDuration")]
        public long? SanctionDuration { get; set; }
        [JsonProperty("reasonTypeCode")]
        public string ReasonTypeCode { get; set; }
        [JsonProperty("resourceCode")]
        public long? ResourceCode { get; set; }
        [JsonProperty("useType")]
        public long? UseType { get; set; }
        [JsonProperty("consumptionPlaceCode")]
        public long? ConsumptionPlaceCode { get; set; }
        [JsonProperty("isicEconomicalSection")]
        public string IsicEconomicalSection { get; set; }
        [JsonProperty("isicSubEconomicalSection")]
        public string IsicSubEconomicalSection { get; set; }
        [JsonProperty("loanTypeCode")]
        public string LoanTypeCode { get; set; }
        [JsonProperty("minimumTotalGrantAmount")]
        public long? MinimumTotalGrantAmount { get; set; }
    }
}
