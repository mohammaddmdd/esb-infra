using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.SettlementRequest.Models.SubModels
{
    public class Info
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }
    }
}
