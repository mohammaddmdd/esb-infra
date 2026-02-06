using Newtonsoft.Json;

namespace Mediator.Ex.AutoNovin.Token.Models
{
    public class OutputRequestModels
    {
        [JsonProperty("userID")]
        public string UserID { get; set; }

        [JsonProperty("userPWD")]
        public string UserPWD { get; set; }

        public static OutputRequestModels Set(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;
            return new OutputRequestModels()
            {
                UserID = username,
                UserPWD = password
            };
        }
    }
}
