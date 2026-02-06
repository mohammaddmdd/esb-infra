using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels
{
    public class ResponseDelivery
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("option_id")]
        public long? OptionId { get; set; }

        [JsonProperty("from")]
        public long? From { get; set; }

        [JsonProperty("to")]
        public long? To { get; set; }
    }
}
