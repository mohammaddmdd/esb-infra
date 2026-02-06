using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.Delete.Models
{
    public class Response
    {
        [JsonProperty("state")]
        public string State { get; set; }

        [JsonProperty("res_code")]
        public long? ResCode { get; set; }

        [JsonProperty("res_message")]
        public string ResMessage { get; set; }
    }
}