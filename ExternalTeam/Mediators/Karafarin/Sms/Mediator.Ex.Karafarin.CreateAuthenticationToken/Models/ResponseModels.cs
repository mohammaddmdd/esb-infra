
using Newtonsoft.Json;

namespace Mediator.Ex.Karafarin.CreateAuthenticationToken.Models
{
    public class Response
    {
        [JsonProperty("expiration")]
        public long? Expiration { get; set; }

        [JsonProperty("expirationStr")]
        public string ExpirationStr { get; set; }

        [JsonProperty("jwtToken")]
        public string JwtToken { get; set; }
    }
}
