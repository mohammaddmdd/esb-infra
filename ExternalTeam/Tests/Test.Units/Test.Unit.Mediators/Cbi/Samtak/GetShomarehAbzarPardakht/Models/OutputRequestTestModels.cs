using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Samtak.GetShomarehAbzarPardakht.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("username")]
        public string UserName { get; set; }
        [JsonProperty("password")]
        public string PassWord { get; set; }

        public static OutputRequestTest Create(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)) return null;

            return new OutputRequestTest
            {
                UserName = username,
                PassWord = password
            };
        }
    }
}
