using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.CreateDigitalDepositAccount.Models.ResponseModels
{
    public class ResponseRate
    {
        [JsonProperty("myRate")]
        public decimal? MyRate { get; set; }

        [JsonProperty("rate")]
        public decimal? Rate { get; set; }

        [JsonProperty("rateCount")]
        public long? RateCount { get; set; }
    }
}