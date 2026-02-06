using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishFinalize.Models.SubModels
{
    public class Info
    {
        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; set; }
    }
}
