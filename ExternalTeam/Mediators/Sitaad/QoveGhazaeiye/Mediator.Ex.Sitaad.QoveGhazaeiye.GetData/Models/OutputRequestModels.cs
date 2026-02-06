using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.QoveGhazaeiye.GetData.Models
{
    public class OutputRequest
    {
        [JsonProperty("UserName")]
        public string Username { get; set; }

        [JsonProperty("Password")]
        public string Password { get; set; }

        [JsonProperty("MethodeName")]
        public string MethodName { get; set; }

        [JsonProperty("NationalRegisterNo")]
        public string NationalRegisterNumber { get; set; }

        [JsonProperty("SecretNo")]
        public string SecretNumber { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string username, string password , string methodName)
        {
            if (inputRequest is null)
                return null;

            return new OutputRequest
            {
                Username = username,
                Password = password,
                MethodName = methodName,
                SecretNumber = inputRequest.SecretNumber,
                NationalRegisterNumber = inputRequest.NationalRegisterNumber
            };
        }
    }
}
