using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.GetToken.Models.SubModels
{
    public class Data
    {
        [JsonProperty("success")]
        public bool? Success { get; set; }

        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("expiresAt")]
        public string ExpiresAt { get; set; }

        [JsonProperty("error")]
        public bool? Error { get; set; }

        [JsonProperty("message")]
        public string Message { get; set; }
    }
}
