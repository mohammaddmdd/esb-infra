using Newtonsoft.Json;

namespace Mediator.Edgham.TosanAuthenticate.Models
{
    public class Response
    {
        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("msg")]
        public string Message { get; set; }
    }
}


