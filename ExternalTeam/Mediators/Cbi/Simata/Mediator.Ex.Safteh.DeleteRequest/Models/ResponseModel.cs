using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.DeleteRequest.Models
{
    public class Response
    {
        [JsonProperty("resCode")]
        public int? ResCode { get; set; }

        [JsonProperty("resMessage")]
        public string ResMessage { get; set; }

        [JsonProperty("info")]
        public object Info { get; set; }
    }
}
