using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models.ResponseModels
{
    internal class ResponseCategory
    {
        [JsonProperty("active")]
        public bool? Active { get; set; }

        [JsonProperty("displayName")]
        public string DisplayName { get; set; }

        [JsonProperty("id")]
        public long? Id { get; set; }

        [JsonProperty("insertTimestamp")]
        public long? InsertTimestamp { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("ownerId")]
        public long? OwnerId { get; set; }

        [JsonProperty("updateTimestamp")]
        public long? UpdateTimestamp { get; set; }

        [JsonProperty("userDefined")]
        public bool? UserDefined { get; set; }
    }
}