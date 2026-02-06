using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationGetBizEvent.Models.ResponseModels
{
    public class EventResponse
    {
        [JsonProperty("eventId")]
        public long? EventId { get; set; }

        [JsonProperty("eventName")]
        public string EventName { get; set; }

        [JsonProperty("profiles")]
        public List<EventProfileResponse> Profiles { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("profileCount")]
        public long? ProfileCount { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
