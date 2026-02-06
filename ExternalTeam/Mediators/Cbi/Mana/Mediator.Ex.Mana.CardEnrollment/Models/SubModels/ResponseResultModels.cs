using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Mana.CardEnrollment.Models.SubModels
{
    public class SuccessResponseResult
    {
        [JsonProperty("trace")]
        public string Trace { get; set; }        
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
