using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.ShareEntity.Models.ResponseModels
{
    public class ResponseEntity
    {
        [JsonProperty("hash")]
        public string Hash { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("owner")]
        public ResponseOwner Owner { get; set; }

        [JsonProperty("uploader")]
        public ResponseUploader Uploader { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("size")]
        public long? Size { get; set; }

        [JsonProperty("created")]
        public long? Created { get; set; }

        [JsonProperty("updated")]
        public long? Updated { get; set; }

        [JsonProperty("extension")]
        public string Extension { get; set; }

        [JsonProperty("version")]
        public long? Version { get; set; }

        [JsonProperty("indexState")]
        public string IndexState { get; set; }

        [JsonProperty("cachePolicy")]
        public string CachePolicy { get; set; }

        [JsonProperty("sha256")]
        public string SHA256 { get; set; }

        [JsonProperty("md5")]
        public string MD5 { get; set; }
    }
}
