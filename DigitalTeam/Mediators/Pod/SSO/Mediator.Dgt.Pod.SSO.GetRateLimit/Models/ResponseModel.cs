using Mediator.Dgt.Pod.SSO.GetRateLimit.Models.ResponseModels;
using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.SSO.GetRateLimit.Models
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