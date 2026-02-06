using Mediator.Dgt.Pod.PodSpace.SearchDocument.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.SearchDocument.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public long? Status { get; set; }

        [JsonProperty("path")]
        public string Path { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("reference")]
        public string Reference { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("result")]
        public ResponseData Result { get; set; }
    }
}