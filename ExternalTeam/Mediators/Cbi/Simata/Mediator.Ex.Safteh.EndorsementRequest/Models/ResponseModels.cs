using Mediator.Ex.Safteh.EndorsementRequest.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.EndorsementRequest.Models
{
    public class Response
    {
        [JsonProperty("resCode")]
        public int? ResCode { get; set; }
        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }
        [JsonProperty("info")]
        public Info Info { get; set; }
    }   
}
