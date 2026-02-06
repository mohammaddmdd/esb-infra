using Newtonsoft.Json;
using Mediator.Ex.SaftehV3Hovita.PublishRequestInfo.Models.SubModels;

namespace Mediator.Ex.SaftehV3Hovita.PublishRequestInfo.Models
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
