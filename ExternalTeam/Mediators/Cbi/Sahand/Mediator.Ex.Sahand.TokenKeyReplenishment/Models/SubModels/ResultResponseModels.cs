using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.TokenKeyReplenishment.Models.SubModels
{
    public class SahandSuccesResultResponse
    {
        [JsonProperty("trace")]
        public long? Trace { get; set; }

        [JsonProperty("tokenRequestorId")]
        public long? TokenRequestorId { get; set; }
        
        [JsonProperty("nextSessionKey")]
        public string NextSessionKey { get; set; }

        [JsonProperty("encSukSet")]
        public DigitalEnvelope EncSukSet { get; set; }
    }
    public class SahandUnsuccesResultResponse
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
