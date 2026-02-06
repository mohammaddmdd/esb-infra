using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.PublishSepamRequest.Models.SubModels
{
    public class Info
    {
        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }
    }
}
