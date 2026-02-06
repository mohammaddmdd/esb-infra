using Newtonsoft.Json;

namespace Mediator.BusinessRule.WebService.Login.Models
{
    public class OutputRequest
    {

        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        public static OutputRequest Create(string username, string password)
        {
            return new OutputRequest { Username = username, Password = password };
        }
    }
}
