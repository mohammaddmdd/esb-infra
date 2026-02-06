using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.FetchDocument.Models.SubModels
{
    public class Info
    {
        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }

        [JsonProperty("count")]
        public long? Count { get; set; }
    }
}
