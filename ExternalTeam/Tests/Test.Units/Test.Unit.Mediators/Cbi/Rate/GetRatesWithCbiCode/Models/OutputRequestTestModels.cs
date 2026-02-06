using Newtonsoft.Json;

namespace Test.Unit.Mediators.Cbi.Rate.GetRatesWithCbiCode.Models
{
    public class OutputRequestTest
    {
        [JsonProperty("date")]
        public string Date { get; set; }

        [JsonProperty("persianDate")]
        public string PersianDate { get; set; }

        [JsonProperty("payType")]
        public string PayType { get; set; }

        [JsonProperty("userName")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        public static OutputRequestTest Set(InputRequestTest inputRequest)
        {
            return new OutputRequestTest
            {
                Date = inputRequest.Date,
                PersianDate = inputRequest.PersianDate,
                PayType = inputRequest.PayType
            };
        }

        public static void Set(OutputRequestTest outputRequest, string username, string password)
        {
            outputRequest.Username = username;
            outputRequest.Password = password;
        }
    }
}
