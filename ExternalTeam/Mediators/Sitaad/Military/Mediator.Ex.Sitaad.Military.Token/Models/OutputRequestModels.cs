using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Military.Token.Models
{
    public class OutputRequest
    {
        [JsonProperty("client_id")]
        public string ClientId { get; set; }

        [JsonProperty("client_secret")]
        public string ClientSecret { get; set; }

        [JsonProperty("grant_type")]
        public string GrantType { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        public static OutputRequest Create(string username, string password, string grantType, string clientId, string clientSecret)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(grantType) || string.IsNullOrWhiteSpace(clientId) || string.IsNullOrWhiteSpace(clientSecret))
                return null;
                 
            return new OutputRequest
            {
                ClientId = clientId,
                ClientSecret = clientSecret,
                GrantType = grantType,
                Username = username,
                Password = password
            }; 
        }
    }
}
