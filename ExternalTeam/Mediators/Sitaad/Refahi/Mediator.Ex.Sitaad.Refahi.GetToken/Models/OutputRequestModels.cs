using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.GetToken.Models
{
    public class OutputRequest
    {                
        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        public static OutputRequest Create(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            return new OutputRequest
            {                
                Username = username,
                Password = password
            };
        }
    }
}
