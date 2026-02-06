using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.Guarantee.Models.SubModels
{
    public class InfoResponse
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }
    }
}
