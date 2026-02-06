using Newtonsoft.Json;
using Mediator.Ex.Safteh.Fetch.Models.SubModels;

namespace Mediator.Ex.Safteh.Fetch.Models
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
