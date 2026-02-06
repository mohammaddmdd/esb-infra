using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.DeleteBlockedIdentity.Models
{
    public class Response
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("description")]
        public string Description { get; set; }
    }
}