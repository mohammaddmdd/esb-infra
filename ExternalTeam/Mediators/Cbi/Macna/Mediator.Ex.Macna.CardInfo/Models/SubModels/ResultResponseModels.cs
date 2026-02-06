using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Macna.CardInfo.Models.SubModels
{
    public class SuccessResult
    {
        [JsonProperty("trace")]
        public long? Trace { get; set; }

        [JsonProperty("macnaCode")]
        public string MacnaCode { get; set; }

        [JsonProperty("newMacnaCode")]
        public string NewMacnaCode { get; set; }       
    }

    public class UnSuccessResult
    {
        [JsonProperty("code")]
        public long? Code { get; set; }

        [JsonProperty("param")]
        public string Param { get; set; }

        [JsonProperty("values")]
        public List<object> Values { get; set; }

        [JsonProperty("description")]
        public string Desc { get; set; }
    }
}
