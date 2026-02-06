using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Sahand.TokenDelete.Models.SubModels
{
    public class SahandSuccesResultResponse
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }
        [JsonProperty("tokenRequestorId")]
        public string TokenRequestorId { get; set; }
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
