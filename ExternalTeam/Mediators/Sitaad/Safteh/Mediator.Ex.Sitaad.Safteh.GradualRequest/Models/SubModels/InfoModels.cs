using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.GradualRequest.Models.SubModels
{
    public class Info
    {
        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("clientName")]
        public string ClientName { get; set; }

        [JsonProperty("requestType")]
        public string RequestType { get; set; }
    }
}