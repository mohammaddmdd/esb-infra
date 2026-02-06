using Newtonsoft.Json;

namespace Mediator.Ex.FavaCar.Token.Models
{
    public class OutputRequest
    {
        [JsonProperty("userID")]
        public string UserID { get; set; }

        [JsonProperty("userPWD")]
        public string UserPWD { get; set; }

        public static OutputRequest Set(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;
            return new OutputRequest()
            {
                UserID = username,
                UserPWD = password
            };
        }
    }
}
