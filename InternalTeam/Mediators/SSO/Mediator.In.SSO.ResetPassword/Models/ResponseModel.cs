using Newtonsoft.Json;

namespace Mediator.In.SSO.ResetPassword.Models
{
    public class ResponseModel
    {
        [JsonProperty("successful")]
        public string Successful { get; set; }

        [JsonProperty("code")]
        public string Code { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }

        [JsonProperty("time")]
        public long Time { get; set; }

        [JsonProperty("additionalData")]
        public List<AdditionalDatum> AdditionalData { get; set; }
    }

    public class AdditionalDatum
    {
        public string paramPath { get; set; }
        public string paramName { get; set; }
        public string paramDesc { get; set; }
    }
}