using Mediator.Dgt.Pod.SSO.UpdateRateLimit.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Sso.UpdateRateLimit.Models
{
    public class Response
    {
        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }

        [JsonProperty("credit")]
        public long? Credit { get; set; }

        [JsonProperty("creditInterval")]
        public long? CreditInterval { get; set; }

        [JsonProperty("timeUnit")]
        public string TimeUnit { get; set; }

        [JsonProperty("user")]
        public ResponseUser User { get; set; }
    }
}