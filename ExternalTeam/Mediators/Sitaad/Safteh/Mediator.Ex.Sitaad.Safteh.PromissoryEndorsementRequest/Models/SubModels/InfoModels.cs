using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryEndorsementRequest.Models.SubModels
{
    public class Info
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }

        [JsonProperty("clientName")]
        public string ClientName { get; set; }

        [JsonProperty("enClientName")]
        public string EnClientName { get; set; }

        [JsonProperty("requestType")]
        public string RequestType { get; set; }
    }
}
