using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Dgt.PodNotinou.GetProfileEvents.Models.ResponseModels
{
    public class ResponseContent
    {
        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("eventName")]
        public string EventName { get; set; }

        [JsonProperty("eventId")]
        public long? EventId { get; set; }

        [JsonProperty("profiles")]
        public List<ResponseProfile> Profiles { get; set; }

        [JsonProperty("profileCount")]
        public long? ProfileCount { get; set; }
    }
}
