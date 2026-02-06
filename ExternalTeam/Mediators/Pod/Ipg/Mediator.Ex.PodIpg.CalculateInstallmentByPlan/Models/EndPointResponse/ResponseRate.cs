using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.CalculateInstallmentByPlan.Models.EndPointResponse
{
    public class RateSrv
    {
        [JsonProperty("myRate")]
        public decimal? MyRate { get; set; }
        [JsonProperty("rate")]
        public decimal? Rate { get; set; }
        [JsonProperty("rateCount")]
        public long? RateCount { get; set; }
    }
}
