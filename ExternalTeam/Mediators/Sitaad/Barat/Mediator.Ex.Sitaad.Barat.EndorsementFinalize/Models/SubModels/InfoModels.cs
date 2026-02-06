using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.EndorsementFinalize.Models.SubModels
{
    public class Info
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }

    }
}
