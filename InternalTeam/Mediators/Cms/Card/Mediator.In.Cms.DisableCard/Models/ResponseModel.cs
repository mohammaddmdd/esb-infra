using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.In.Cms.DisableCard.Models
{
    public class ResponseModel
    {
        [JsonProperty("serviceRsCode")]
        public int ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}