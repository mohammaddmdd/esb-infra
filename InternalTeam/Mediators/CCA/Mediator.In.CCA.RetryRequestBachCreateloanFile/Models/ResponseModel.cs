using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.CCA.RetryRequestBachCreateloanFile.Models
{
    public class ResponseModel
    {
        [JsonProperty("isSuccess")]
        public string IsSuccess { get; set; }
        [JsonProperty("rsCode")]
        public string RsCode { get; set; }
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("errors")]
        public List<string> Errors { get; set; }
    }
}
