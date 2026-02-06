using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.SettlementFinalize.Models.SubModels
{
    public class Info
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }
    }
}
