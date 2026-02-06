using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Models.ResponseModels
{
    public class ResponseOption
    {
        [JsonProperty("option_id")]
        public long? OptionId { get; set; }

        [JsonProperty("title")]
        public string Title { get; set; }

        [JsonProperty("from")]
        public long? From { get; set; }

        [JsonProperty("to")]
        public long? To { get; set; }
    }
}
