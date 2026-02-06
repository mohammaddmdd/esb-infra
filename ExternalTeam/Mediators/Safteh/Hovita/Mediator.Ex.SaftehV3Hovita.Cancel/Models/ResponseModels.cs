using Newtonsoft.Json;

namespace Mediator.Ex.SaftehV3Hovita.Cancel.Models
{
    public class Response
    {
        [JsonProperty("resCode")]
        public long? ResCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }        
    }
}
