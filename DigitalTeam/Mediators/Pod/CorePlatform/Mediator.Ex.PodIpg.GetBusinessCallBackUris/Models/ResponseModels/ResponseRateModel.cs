using Newtonsoft.Json;

namespace Mediator.Ex.PodIpg.GetBusinessCallBackUris.Models.ResponseModels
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
