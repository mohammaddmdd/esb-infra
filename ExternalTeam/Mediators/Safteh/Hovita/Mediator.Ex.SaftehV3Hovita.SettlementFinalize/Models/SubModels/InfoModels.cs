using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.SettlementFinalize.Models.SubModels
{
    public class Info
    {       
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }
    }
}
