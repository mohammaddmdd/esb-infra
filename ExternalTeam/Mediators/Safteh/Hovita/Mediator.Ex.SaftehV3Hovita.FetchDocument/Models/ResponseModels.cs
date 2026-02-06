using Mediator.Ex.SaftehV3Hovita.FetchDocument.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.FetchDocument.Models
{
    public class Response
    {
        [JsonProperty("resCode")]
        public long? ResCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [JsonProperty("info")]
        public Info Info { get; set; }

    }
}
