using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.EndorsementRequest.Models.SubTestModels
{
    public class InfoTest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }
        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }
    }
}
