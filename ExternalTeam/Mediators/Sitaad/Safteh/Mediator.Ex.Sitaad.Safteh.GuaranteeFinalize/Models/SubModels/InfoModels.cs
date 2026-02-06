using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.GuaranteeFinalize.Models.SubModels
{
    public class Info
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }
    }
}