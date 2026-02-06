using Newtonsoft.Json;

namespace Mediator.Dgt.PodDgt.AsreDadeGetToken.Models.ResponseModels
{
    public class ResponseAuthorization
    {
        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("expiration_time")]
        public long? ExpirationTime { get; set; }
    }
}
