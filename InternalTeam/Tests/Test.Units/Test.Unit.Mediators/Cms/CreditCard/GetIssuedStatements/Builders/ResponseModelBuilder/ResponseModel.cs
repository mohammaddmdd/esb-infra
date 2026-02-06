using Newtonsoft.Json;
using System.Collections.Generic;

namespace Test.Unit.Mediators.Cms.CreditCard.GetIssuedStatements.Builders.ResponseModelBuilder
{
    public class Response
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