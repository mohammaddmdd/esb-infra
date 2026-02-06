using Mediator.Ex.SaftehV3Hovita.Inquiry.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.Inquiry.Models
{
    public class Response
    {
        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [JsonProperty("resCode")]
        public long? ResCode { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }
    }
}
