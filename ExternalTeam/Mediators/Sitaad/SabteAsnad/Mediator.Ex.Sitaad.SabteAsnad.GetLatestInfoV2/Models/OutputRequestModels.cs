using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models
{
    public class OutputRequest
    {
        [JsonProperty("TheCCompany")]
        public OutputCompany TheCCompany { get; set; }

        [JsonProperty("UserName")]
        public string Username { get; set; }

        [JsonProperty("PassWord")]
        public string Password { get; set; }

        public static OutputRequest Create(InputRequest inputRequest , string username, string password)
        {
            if(inputRequest is null || string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return null;

            return new OutputRequest
            {
                TheCCompany = OutputCompany.Create(inputRequest.TheCCompany),
                Username = username,
                Password = password
            };

        }
    }

    public class OutputCompany
    {
        [JsonProperty("NationalCode")]
        public string NationalCode { get; set; }

        [JsonProperty("Name")]
        public string Name { get; set; }

        public static OutputCompany Create(InputCompany inputRequest)
        {
            if(inputRequest is null)
                return null;

            return new OutputCompany 
            {
                NationalCode = inputRequest.NationalCode,
                Name = inputRequest.Name,
            };
        }
    }
}
