using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementRequest.Models.SubModels
{
    public class InfoTest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }
    }
}
