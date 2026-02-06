using Newtonsoft.Json;

namespace Mediator.Ex.Hovita.Barat.GetToken.Models
{
    public class Response
    {
        [JsonProperty("access_token")]
        public string AccessToken { get; set; }

        [JsonProperty("expires_in")]
        public string ExpiresIn { get; set; }

        [JsonProperty("refresh_expires_in")]
        public long? RefreshExpiresIn { get; set; }

        [JsonProperty("token_type")]
        public string TokenType { get; set; }

        [JsonProperty("not-before-policy")]
        public long? NotBeforePolicy { get; set; }

        [JsonProperty("scope")]
        public string Scope { get; set; }
    }
}
