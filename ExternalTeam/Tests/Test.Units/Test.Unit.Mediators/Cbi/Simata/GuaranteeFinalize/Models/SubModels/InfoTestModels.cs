using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.GuaranteeFinalize.Models.SubModels
{
    public class InfoResponseTest
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }
    }
}
