using Newtonsoft.Json;

namespace Mediator.In.Cms.RequestAndIssueLoanCard.Models
{
    public class ResponseModel
    {
        [JsonProperty("cardPAN")]
        public string CardPAN { get; set; }

        [JsonProperty("expireDate")]
        public string ExpireDate { get; set; }

        [JsonProperty("serviceRsCode")]
        public int ServiceRsCode { get; set; }

        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}