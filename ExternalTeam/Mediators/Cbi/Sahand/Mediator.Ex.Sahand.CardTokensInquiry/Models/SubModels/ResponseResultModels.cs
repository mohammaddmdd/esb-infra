using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.CardTokensInquiry.Models.SubModels
{
    public class SuccessResponseResult
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("tokens")]
        public List<TokenInfoResponse> Tokens { get; set; }
    }

    public class FailedResponseResult
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("param")]
        public string Param { get; set; }

        [JsonProperty("values")]
        public List<object> Values { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
