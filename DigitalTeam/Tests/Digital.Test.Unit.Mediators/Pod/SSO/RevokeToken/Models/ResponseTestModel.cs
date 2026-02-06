using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.SSO.RevokeToken.Models
{
    public class ResponseTest
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }
}
