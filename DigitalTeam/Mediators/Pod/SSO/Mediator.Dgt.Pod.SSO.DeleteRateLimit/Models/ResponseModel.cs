using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.DeleteRateLimit.Models
{
    public class Response
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }
}