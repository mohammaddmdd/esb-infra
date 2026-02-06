using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Macna.GetCode.Models.SubModels
{
    public class ResultResponse
    {
        [JsonProperty("trace")]
        public long? Trace { get; set; }

        [JsonProperty("macnaCode")]
        public string MacnaCode { get; set; }

        [JsonProperty("creditDeclarationReference")]
        public string CreditDeclarationReference { get; set; }
    }
    public class UnsuccessResultResponse
    {
        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("param")]
        public string Param { get; set; }

        [JsonProperty("values")]
        public List<object> Values { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}
