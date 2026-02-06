using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.BonyadeShahid.GetIsgrInfo
{
    public class OutputRequest
    {
        [JsonProperty("NationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("UserName")]
        public string Username { get; set; }

        [JsonProperty("Password")]
        public string Password { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string username, string password)
        {
            if (inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)) 
                return null;

            return new OutputRequest
            {
                NationalCode = inputRequest.NationalCode,
                Username= username,
                Password = password
            };
        }
    }
}
