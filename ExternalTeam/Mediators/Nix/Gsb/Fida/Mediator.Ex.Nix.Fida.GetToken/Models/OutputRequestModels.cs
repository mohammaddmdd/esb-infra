using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Fida.GetToken.Models
{
    public class OutputRequest
    {
        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("grant_type")]
        public string GrantType { get; set; }

        public static OutputRequest Create(string grantType, string username, string password)
        {
            if (string.IsNullOrWhiteSpace(grantType) || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            return new OutputRequest
            {
                Username = username,
                Password = password,
                GrantType = grantType
            };
        }
    }
}
