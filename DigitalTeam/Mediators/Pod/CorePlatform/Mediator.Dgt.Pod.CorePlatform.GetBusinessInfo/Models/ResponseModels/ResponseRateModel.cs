using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models.ResponseModels
{
    public class ResponseRate
    {
        [JsonProperty("myRate")]
        public long? MyRate { get; set; }

        [JsonProperty("rate")]
        public long? Rate { get; set; }

        [JsonProperty("rateCount")]
        public long? RateCount { get; set; }
    }
}
