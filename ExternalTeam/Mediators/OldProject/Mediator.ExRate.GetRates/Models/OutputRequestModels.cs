using Newtonsoft.Json;

namespace Mediator.Ex.Rate.GetRatesOld.Models
{
    public class OutputRequest
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("persianDate")]
        public string PersianDate { get; set; }

        [JsonProperty("userName")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        public static OutputRequest Set(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest == null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;
            return new OutputRequest
            {
                Date = inputRequest.Date,
                PersianDate = inputRequest.PersianDate,
                Username = username,
                Password = password
            };
        }
    }
}
