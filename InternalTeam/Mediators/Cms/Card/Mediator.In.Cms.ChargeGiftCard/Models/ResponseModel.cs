using Newtonsoft.Json;

namespace Mediator.In.Cms.ChargeGiftCard.Models
{
    public class ResponseModel
    {
        [JsonProperty("message")]
        public string Message { get; set; }
        [JsonProperty("serviceRsCode")]
        public string ServiceRsCode { get; set; }
        [JsonProperty("serviceRsCodeString")]
        public string ServiceRsCodeString { get; set; }
        [JsonProperty("documentTrxNumber")]
        public string DocumentTrxNumber { get; set; }
    }
}