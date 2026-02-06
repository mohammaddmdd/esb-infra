using Newtonsoft.Json;

namespace Mediator.In.SSO.SentCustomerVerificationOtp.Models
{
    public class ResponseModel
    {
        [JsonProperty("successful")]
        public string Successful { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("mobileNumber")]
        public string MobileNumber { get; set; }

        [JsonProperty("iat")]
        public string Iat { get; set; }

        [JsonProperty("ttl")]
        public string Ttl { get; set; }
    }
}