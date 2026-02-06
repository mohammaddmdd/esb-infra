using Mediator.Ex.Hovita.Barat.EndorsementFinalize.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.EndorsementFinalize.Models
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
