using Newtonsoft.Json;
using System.Collections.Generic;
using System.Xml.Serialization;

namespace Mediator.In.Cms.CancelSoldPrepaidCard.Models
{
    public class ResponseModel
    {
        [JsonProperty("documentTrxNumber")]
        public string DocumentTrxNumber { get; set; }
        [JsonProperty("feeTrxNumber")]
        public string FeeTrxNumber { get; set; }

        [JsonProperty("serviceRsCode")]
        public int ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}