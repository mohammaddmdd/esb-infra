using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.PromissoryPublishTemporary.Models.SubModels
{
    public class Info
    {
        [JsonProperty("promissoryId")]
        public string PromissoryId { get; set; }

        [JsonProperty("unSignedPdf")]
        public string UnSignedPdf { get; set; }
    }
}
