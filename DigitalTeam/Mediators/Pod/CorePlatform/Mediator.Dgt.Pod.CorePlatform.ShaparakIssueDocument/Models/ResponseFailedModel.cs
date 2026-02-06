using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument.Models
{
    public class ResponseFailed
    {
        [JsonProperty("result")]
        public string Result { get; set; }
    }
}