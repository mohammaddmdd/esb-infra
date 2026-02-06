using Newtonsoft.Json;

namespace Mediator.Ex.Pod.GetEventsBasic.Models.ResponseModels
{
    public class BasicEventResponse
    {
        [JsonProperty("id", NullValueHandling = NullValueHandling.Ignore)]
        public long? Id { get; set; }

        [JsonProperty("eventName", NullValueHandling = NullValueHandling.Ignore)]
        public string EventName { get; set; }

        [JsonProperty("businessActivation", NullValueHandling = NullValueHandling.Ignore)]
        public bool? BusinessActivation { get; set; }

        [JsonProperty("insertTimestamp", NullValueHandling = NullValueHandling.Ignore)]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp", NullValueHandling = NullValueHandling.Ignore)]
        public long? UpdateTimestamp { get; set; }
    }
}
