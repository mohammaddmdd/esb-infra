using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodPublicEntity.Models
{
    public class ResponseData
    {
        [JsonProperty("hash")]
        public string Hash { get; set; }

        [JsonProperty("entity")]
        public EntityResponse Entity { get; set; }

        [JsonProperty("entityType")]
        public string EntityType { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("level")]
        public string Level { get; set; }

        [JsonProperty("expiration")]
        public long? Expiration { get; set; }

        [JsonProperty("creator")]
        public PersonResponse Creator { get; set; }

        [JsonProperty("created")]
        public long? Created { get; set; }

        [JsonProperty("updated")]
        public long? Updated { get; set; }
    }
}
