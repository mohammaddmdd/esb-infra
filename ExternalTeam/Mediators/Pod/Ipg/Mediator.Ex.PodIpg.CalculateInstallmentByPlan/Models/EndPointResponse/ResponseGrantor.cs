using Newtonsoft.Json;
namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class ResponseGrantor
    {
        [JsonProperty("id")]
        public long? Id { get; set; }
        [JsonProperty("business")]
        public ResponseBusiness Business { get; set; }
        [JsonProperty("supplyAmountTypeCode")]
        public string SupplyAmountTypeCode { get; set; }
        [JsonProperty("supplyAmountValue")]
        public string SupplyAmountValue { get; set; }
        [JsonProperty("enable")]
        public bool? Enable { get; set; }
        [JsonProperty("guild")]
        public ResponseGuild Guild { get; set; }
        [JsonProperty("interestGuild")]
        public ResponseGuild InterestGuild { get; set; }
        [JsonProperty("penaltyGuild")]
        public ResponseGuild PenaltyGuild { get; set; }
    }
}
