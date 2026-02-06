using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.SettlementRequest.Models.SubModels
{
    public class Info
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }

        [JsonProperty("clientName")]
        public string ClientName { get; set; }

        [JsonProperty("requestType")]
        public string requestType { get; set; }
    }
}
