using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Military.VazifeGetLastConscriptStatus.Models
{
    public class OutputRequest
    {
        [JsonProperty("username")]
        public string Username { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }              

        public static OutputRequest Create(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            return new OutputRequest
            {
                Password = password,
                Username = username,
                NationalCode = inputRequest.NationalCode
            };
        }
    }
}
