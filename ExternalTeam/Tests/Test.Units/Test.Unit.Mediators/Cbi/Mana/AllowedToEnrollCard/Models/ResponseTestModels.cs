using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cbi.Mana.AllowedToEnrollCard.Models
{
    public class ResponseTest
    {
        [JsonProperty("status")]
        public int? Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }

    public class SuccessedResponseTest : ResponseTest
    {
        [JsonProperty("result")]
        public SuccessedResultTest SuccessResult { get; set; }
    }
    public class FailedResponseTest : ResponseTest
    {
        [JsonProperty("result")]
        public List<FailedResponseItemTest> FailedResult { get; set; }
    }
    public class SuccessedResultTest
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("allowedResult")]
        public int? AllowedResult { get; set; }
    }


    public class FailedResponseItemTest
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
