using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.StateInquiry.Models.SubModels
{
    public class Info
    {
        [JsonProperty("state")]
        public string State { get; set; }
    }
}
