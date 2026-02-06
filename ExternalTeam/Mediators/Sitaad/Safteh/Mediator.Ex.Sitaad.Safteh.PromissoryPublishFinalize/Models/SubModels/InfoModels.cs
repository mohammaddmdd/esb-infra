using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.PromissoryPublishFinalize.Models.SubModels
{
    public class Info
    {
        [JsonProperty("promissoryId")]
        public string PromissoryId { get; internal set; }

        [JsonProperty("multiSignedPdf")]
        public string MultiSignedPdf { get; internal set; }
    }
}