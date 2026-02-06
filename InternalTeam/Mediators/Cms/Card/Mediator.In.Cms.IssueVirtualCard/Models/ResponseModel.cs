using Newtonsoft.Json;
using System.Xml.Serialization;

namespace Mediator.In.Cms.IssueVirtualCard.Models
{
    public class ResponseModel
    {
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("serviceRsCode")]
        public int ServiceRsCode { get; set; }
        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }
        [JsonProperty("cardPAN")]
        public string CardPAN { get; set; }
        [JsonProperty("expireDate")]
        public string ExpireDate { get; set; }
    }
}