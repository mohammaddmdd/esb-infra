using Newtonsoft.Json;

namespace Mediator.Afra.GetLastConscriptStatusV3.Models
{
    public class OutputRequest
    {
        [JsonProperty("nationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("birthDate")]
        public string BirthDate { get; set; }

        [JsonProperty("password")]
        public string Password { get; set; }

        [JsonProperty("username")]
        public string Username { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            return new OutputRequest
            {
                NationalCode = inputRequest.NationalCode,
                BirthDate = inputRequest.BirthDate,
                Password = password,
                Username = username
            };
        }
    }
}
