using Newtonsoft.Json;
using Mediator.Ex.SaftehV3Hovita.EndorsementFinalize.Models.SubModels;

namespace Mediator.Ex.SaftehV3Hovita.EndorsementFinalize.Models
{
    public class Response
    {
        [JsonProperty("resCode")]
        public long? ResCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        public Info Info { get; set; }        
    }
}
