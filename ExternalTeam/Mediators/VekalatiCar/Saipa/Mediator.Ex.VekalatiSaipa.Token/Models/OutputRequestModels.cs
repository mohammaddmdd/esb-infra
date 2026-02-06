using Newtonsoft.Json;

namespace Mediator.Ex.VekalatiSaipa.Token.Models
{
    public class OutputRequest
    {
        [JsonProperty("username")]
        public string UserName { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        public static OutputRequest Set(string username, string password)
        {
            return new OutputRequest { UserName = username, Password = password };
        }
    }
}
