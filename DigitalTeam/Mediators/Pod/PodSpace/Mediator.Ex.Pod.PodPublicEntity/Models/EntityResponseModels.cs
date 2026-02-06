using Newtonsoft.Json;

namespace Mediator.Ex.Pod.PodPublicEntity.Models
{
    public class EntityResponse
    {
        [JsonProperty("hash")]
        public string Hash { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("parentHash")]
        public string ParentHash { get; set; }

        [JsonProperty("owner")]
        public PersonResponse Owner { get; set; }

        [JsonProperty("uploader")]
        public PersonResponse Uploader { get; set; }

        [JsonProperty("attributes")]
        public string[] Attributes { get; set; }

        [JsonProperty("created")]
        public long? Created { get; set; }

        [JsonProperty("updated")]
        public long? Updated { get; set; }

        [JsonProperty("extension")]
        public string Extension { get; set; }

        [JsonProperty("size")]
        public long? Size { get; set; }

        [JsonProperty("postId")]
        public long? PostId { get; set; }

        [JsonProperty("version")]
        public long? Version { get; set; }

        [JsonProperty("thumbnail")]
        public string Thumbnail { get; set; }
    }
}
