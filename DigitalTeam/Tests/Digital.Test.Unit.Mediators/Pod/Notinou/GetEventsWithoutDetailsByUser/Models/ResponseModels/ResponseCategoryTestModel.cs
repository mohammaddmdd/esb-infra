using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models.ResponseModels
{
    public class ResponseCategoryTest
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