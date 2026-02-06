using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.EndorsementFinalize.Models.SubModels
{
    public class Info
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }

        [JsonProperty("isSuccessfullyInformed")]
        public bool? IsSuccessfullyInformed { get; set; }
        
        [JsonProperty("endorsementSerialnumber")]
        public string EndorsementSerialnumber { get; set; }
        
    }
}
