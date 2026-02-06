using Mediator.In.CCA.PayDividend.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.CCA.PayDividend.Models
{
    public class Response
    {
        [JsonProperty("isSuccess")]
        public bool? IsSuccess { get; set; }

        [JsonProperty("rsCode")]
        public string RsCode { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("errors")]
        public List<string> Errors { get; set; }

        [JsonProperty("data")]
        public ResponseData Data { get; set; }
    }
}