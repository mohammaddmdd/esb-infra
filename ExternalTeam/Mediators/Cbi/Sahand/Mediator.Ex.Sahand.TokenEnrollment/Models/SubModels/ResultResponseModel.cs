using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.TokenEnrollment.Models.SubModels
{
    public class SahandSuccesResultResponse
    {
        [JsonProperty("trace")]
        public string Trace { get; set; } 

        [JsonProperty("tokenRequestorId")]
        public string TokenRequestorId { get; set; }

        [JsonProperty("panUniqueReference")]
        public string PanUniqueReference { get; set; }

        [JsonProperty("termsAndConditions")]
        public string TermsAndConditions { get; set; }

        [JsonProperty("dataValidUntilTimestamp")]
        public string DataValidUntilTimestamp { get; set; }

        [JsonProperty("nextSessionKey")]
        public string NextSessionKey { get; set; }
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
