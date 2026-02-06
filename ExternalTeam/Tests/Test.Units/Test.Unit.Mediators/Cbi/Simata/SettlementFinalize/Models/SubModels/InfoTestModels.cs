using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Simata.SettlementFinalize.Models.SubModels
{
    public class InfoTest
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }
    }
}
