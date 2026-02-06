using Mediator.Dgt.Pod.CorePlatform.IssueDocument.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.CorePlatform.IssueDocument.Models
{
    public class ResponseSuccess
    {
        [JsonProperty("result")]
        public List<ResponseIssueDocument> Result { get; set; }
    }
}