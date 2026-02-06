using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.CardChangeState.Models.SubModels
{
    public class SahandSuccessResponseResult
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("tokens")]
        public List<TokenInfoResponse> Tokens { get; set; }
    }

    public class SahandFailedResponseResult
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
