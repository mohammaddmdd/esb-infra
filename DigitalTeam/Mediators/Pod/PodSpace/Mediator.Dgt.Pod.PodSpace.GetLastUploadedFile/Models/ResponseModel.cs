using Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models
{
    public class Response
    {
        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("path")]
        public string Path { get; set; }

        [JsonProperty("timestamp")]
        public string Timestamp { get; set; }

        [JsonProperty("result")]
        public ResponseGetLastFile Result { get; set; }

        [JsonProperty("reference")]
        public string Reference { get; set; }
    }
}