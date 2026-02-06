

using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResponseModels
{
    public class ResponseFolder
    {
        [JsonProperty("hash")]
        public string Hash { get; set; }

        [JsonProperty("name")]
        public string Name { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("owner")]
        public ResponseUser Owner { get; set; }

        [JsonProperty("uploader")]
        public ResponseUser Uploader { get; set; }

        [JsonProperty("attributes")]
        public List<string> Attributes { get; set; }

        [JsonProperty("created")]
        public long? Created { get; set; }

        [JsonProperty("updated")]
        public long? Updated { get; set; }

        [JsonProperty("accessLevel")]
        public string AccessLevel { get; set; }
    }
}
