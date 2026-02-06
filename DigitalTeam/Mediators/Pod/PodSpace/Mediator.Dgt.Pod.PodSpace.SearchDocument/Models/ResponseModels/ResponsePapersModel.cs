using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels
{
    public class ResponsePapers
    {
        [JsonProperty("fileHash")]
        public string FileHash { get; set; }

        [JsonProperty("status")]
        public string Status { get; set; }
    }
}
