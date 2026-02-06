using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.RequestActivationCode.Models.SubModels
{
    public class SahandSuccesResponseResult
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public string TokenRequestorId { get; set; }

        [JsonProperty("dataValidUntilTimestamp")]
        public string DataValidUntilTimeStamp { get; set; }

        [JsonProperty("nextSessionKey")]
        public string NextSessionKey { get; set; }
    }

    public class SahandUnsuccesResponseResult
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
