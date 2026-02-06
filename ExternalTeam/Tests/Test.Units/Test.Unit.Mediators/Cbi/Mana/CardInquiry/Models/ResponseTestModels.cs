using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Mana.CardInquiry.Models
{
    public class ResponseTest
    {
        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    #region SuccessResponseModel

    public class SuccessResponseTest : ResponseTest
    {

        [JsonProperty("result")]
        public SuccesResultTest SuccesResult { get; set; }
    }

    public class SuccesResultTest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }
    }

    #endregion

    #region FailedResponseModel

    public class FailedResponseTest : ResponseTest
    {
        [JsonProperty("result")]
        public List<ErrorTest> FailedResult { get; set; }
    }

    public class ErrorTest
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

    #endregion
}
