using Newtonsoft.Json;

namespace Mediator.Ex.MilitaryAdvocacy.CancelAccount.Models.SubModels
{
    public class Authorization
    {
        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        public static Authorization Set(string username,string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(username)) return null;

            return new Authorization
            {
                Username = username,
                Password = password,                
            };
        }
    }    
}
