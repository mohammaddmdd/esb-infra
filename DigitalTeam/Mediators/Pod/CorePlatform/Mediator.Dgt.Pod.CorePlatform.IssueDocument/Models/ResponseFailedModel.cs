using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.IssueDocument.Models
{
    public class ResponseFailed
    {
        [JsonProperty("result")]
        public string Result { get; set; }
    }
}