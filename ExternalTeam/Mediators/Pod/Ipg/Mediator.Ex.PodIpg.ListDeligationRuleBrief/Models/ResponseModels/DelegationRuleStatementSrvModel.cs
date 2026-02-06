using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.ListDeligationRuleBrief.Models.ResponseModels
{
    public class DelegationRuleStatementSrv
    {
        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("usePeriod")]
        public string UsePeriod { get; set; }

        [JsonProperty("usePeriodCount")]
        public long? UsePeriodCount { get; set; }

        [JsonProperty("maxTryCount")]
        public long? MaxTryCount { get; set; }
    }
}
