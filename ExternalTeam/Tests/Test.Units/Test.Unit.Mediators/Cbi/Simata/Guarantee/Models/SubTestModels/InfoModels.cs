using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.Guarantee.Models.SubTestModels
{
    public class InfoResponseTest
    {
        [JsonProperty("requestId")]
        public string RequestId { get; set; }

        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }
    }
}
