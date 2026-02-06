using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.PodSpace.PodDownloadFile.Models
{
    public class Response
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("reference")]
        public string Reference { get; set; }
    }
}
