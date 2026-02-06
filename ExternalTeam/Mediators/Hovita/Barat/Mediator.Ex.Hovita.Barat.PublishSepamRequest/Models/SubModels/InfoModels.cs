using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.PublishSepamRequest.Models.SubModels
{
    public class Info
    {
        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }

        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("draftId")]
        public string DraftId { get; set; }
    }
}
