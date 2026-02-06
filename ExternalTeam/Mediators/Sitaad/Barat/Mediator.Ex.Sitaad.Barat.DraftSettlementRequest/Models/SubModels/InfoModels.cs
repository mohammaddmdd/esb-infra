using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.DraftSettlementRequest.Models.SubModels
{
    public class Info
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }
    }
}
