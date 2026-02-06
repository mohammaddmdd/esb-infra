using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.ResetUserPassword.Models
{
    public class Response
    {
        [JsonProperty("expires_in")]
        public long? ExpiresIn { get; set; }

        [JsonProperty("identity")]
        public string Identity { get; set; }

        [JsonProperty("type")]
        public string Type { get; set; }

        [JsonProperty("user_id")]
        public long? UserId { get; set; }

        [JsonProperty("sent_before")]
        public bool? SentBefore { get; set; }

        [JsonProperty("codeLength")]
        public long? CodeLength { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }

        [JsonProperty("url")]
        public string Url { get; set; }
    }
}