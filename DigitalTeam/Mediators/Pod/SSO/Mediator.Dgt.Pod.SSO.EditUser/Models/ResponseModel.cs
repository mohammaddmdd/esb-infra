using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.EditUser.Models
{
    internal class Response
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }
}