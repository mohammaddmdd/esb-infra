using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.LoanPlanList.Models.ResponseResultModels
{
    public class LoanGrantorSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("business")]
        public BusinessSoftSrv Business { get; set; }

        [JsonProperty("supplyAmountTypeCode")]
        public string SupplyAmountTypeCode { get; set; }

        [JsonProperty("supplyAmountValue")]
        public string SupplyAmountValue { get; set; }

        [JsonProperty("enable")]
        public bool? Enable { get; set; }

        [JsonProperty("guild")]
        public GuildSrv Guild { get; set; }

        [JsonProperty("interestGuild")]
        public GuildSrv InterestGuild { get; set; }

        [JsonProperty("penaltyGuild")]
        public GuildSrv PenaltyGuild { get; set; }
    }   
}
