using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.DraftSettlementFinalize.Models.SubModels
{
    public class Info
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }
    }
}