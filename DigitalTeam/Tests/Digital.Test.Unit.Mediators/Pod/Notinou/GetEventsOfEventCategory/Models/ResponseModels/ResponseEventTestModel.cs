using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsOfEventCategory.Models.ResponseModels
{
    public class ResponseEventTest
    {
        [JsonProperty("businessActivation")]
        public bool? BusinessActivation { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("eventName")]
        public string EventName { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }
    }
}
