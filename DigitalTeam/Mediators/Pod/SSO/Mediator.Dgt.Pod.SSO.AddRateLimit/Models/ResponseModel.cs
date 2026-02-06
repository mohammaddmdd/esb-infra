using Newtonsoft.Json;
using Mediator.Dgt.Pod.SSO.AddRateLimit.Models.ResponseModels;

namespace Mediator.Dgt.Pod.SSO.AddRateLimit.Models
{
    public class Response
    {
        [JsonProperty("credit")]
        public long? Credit { get; set; }

        [JsonProperty("creditInterval")]
        public long? CreditInterval { get; set; }

        [JsonProperty("timeUnit")]
        public string TimeUnit { get; set; }

        [JsonProperty("user")]
        public ResponseUser User { get; set; }

        [JsonProperty("error")]
        public string Error { get; set; }

        [JsonProperty("error_description")]
        public string ErrorDescription { get; set; }
    }
}