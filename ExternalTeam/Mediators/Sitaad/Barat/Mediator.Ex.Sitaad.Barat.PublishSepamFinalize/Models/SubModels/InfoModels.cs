using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.PublishSepamFinalize.Models.SubModels
{
    public class Info
    {
        [JsonProperty("draftId")]
        public string DraftId { get; set; }

        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }

        [JsonProperty("state")]
        public string State { get; set; }
    }    
}
