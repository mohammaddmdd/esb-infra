using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.EndorsementFinalize.Models.SubModels
{
    public class Info
    {
        [JsonProperty("MultiSignedPdf")]
        public string MultiSignedPdf { get; set; }
    }    
}
