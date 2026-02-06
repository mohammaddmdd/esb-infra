using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryDocumentFetch.Models.SubModels
{
    public class Info
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }
}
