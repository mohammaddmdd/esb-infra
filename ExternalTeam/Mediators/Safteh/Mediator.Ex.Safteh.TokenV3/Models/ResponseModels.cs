using Newtonsoft.Json;

namespace Mediator.Ex.Safteh.TokenV3.Models
{
    public class Response
    {
        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("res_code")]
        public long? ResCode { get; set; }

        [JsonProperty("res_message")]
        public string ResMessage { get; set; }
    }
}

