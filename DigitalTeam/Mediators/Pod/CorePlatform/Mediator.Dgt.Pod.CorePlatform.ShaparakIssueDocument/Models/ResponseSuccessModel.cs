using Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument.Models
{
    public class ResponseSuccess
    {
        [JsonProperty("result")]
        public List<ResponseIssueDocument> Result { get; set; }
    }
}