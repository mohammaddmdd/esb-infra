using Newtonsoft.Json;

namespace Mediator.Ex.Samtak.GetShomarehAbzarPardakht.Models
{
    public class OutputRequest
    {
        [JsonProperty("username")]
        public string UserName { get; set; }
        [JsonProperty("password")]
        public string Password { get; set; }

        public static OutputRequest Create(string username,string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)) return null;

            return new OutputRequest
            {
                UserName = username,
                Password = password
            };
        }
    }
}
