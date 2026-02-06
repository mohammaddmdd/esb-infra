using Mediator.In.Cms.GetIssuedStatements.Models.ResponseModels;
using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.In.Cms.GetIssuedStatements.Models
{
    internal class Response
    {
        [JsonProperty("serviceRsCode")]
        public int? ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("fileNumbers")]
        public List<ResponseFileNumbers> FileNumbers { get; set; }
    }
}