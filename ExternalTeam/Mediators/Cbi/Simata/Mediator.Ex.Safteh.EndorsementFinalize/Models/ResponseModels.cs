using Newtonsoft.Json;
using Mediator.Ex.Safteh.EndorsementFinalize.Models.SubModels;

namespace Mediator.Ex.Safteh.EndorsementFinalize.Models
{
    public class Response
    {
        [JsonProperty("resCode")]
        public int? ResCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [JsonProperty("info")]
        public InfoResponse Info { get; set; }        
    }
}
