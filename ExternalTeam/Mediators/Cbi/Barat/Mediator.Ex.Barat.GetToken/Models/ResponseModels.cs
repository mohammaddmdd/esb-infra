using Newtonsoft.Json;

namespace Mediator.Ex.Barat.GetToken.Models
{
    public class Response
    {
        [JsonProperty("token")]
        public string Token { get; set; }

        [JsonProperty("expiresInMinute")]
        public long? ExpiresInMinute { get; set; }
    }
}
