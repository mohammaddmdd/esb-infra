using Newtonsoft.Json;

namespace Mediator.Ex.SmartTurn.GetToken.Models
{
    public class OutputRequest
    {
        [JsonProperty("username")]
        public string UserName { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        public static  OutputRequest Create(string userName, string password)
        {
            if (string.IsNullOrWhiteSpace(userName) || string.IsNullOrWhiteSpace(password))
                return null;

            return new OutputRequest
            {
                UserName = userName,
                Password = password
            };
        }
    }
}
