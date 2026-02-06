using Newtonsoft.Json;
using System.Collections.Generic;
using Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models.SubModels;

namespace Test.Unit.Mediators.Cbi.Sahand.CardTokensInquiry.Models
{
    public class ResponseTest
    {
        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class SuccessResponseTest : ResponseTest
    {
        [JsonProperty("result")]
        public SuccessResponseResultTest Result { get; set; }
    }

    public class UnSuccessResponseTest : ResponseTest
    {
        [JsonProperty("result")]
        public List<FailedResponseResultTest> Result { get; set; }
    }
}
