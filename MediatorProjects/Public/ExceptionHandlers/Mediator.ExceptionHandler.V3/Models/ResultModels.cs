using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.ExceptionHandler.V3.Models
{
    public class FailedResult
    {
        [JsonProperty("status")]
        public int Status { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }

        [JsonProperty("result")]
        public List<ResultData> Result { get; set; }
    }

    public class ResultData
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
