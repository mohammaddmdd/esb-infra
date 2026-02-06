using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models.SubModels
{
    public class SuccessResponseResultTest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("tokens")]
        public List<TokenInfoResponse> Tokens { get; set; }
    }

    public class FailedResponseResultTest
    {
        [JsonProperty("Code")]
        public string Code { get; set; }

        [JsonProperty("Param")]
        public string Param { get; set; }

        [JsonProperty("Values")]
        public List<object> Values { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
