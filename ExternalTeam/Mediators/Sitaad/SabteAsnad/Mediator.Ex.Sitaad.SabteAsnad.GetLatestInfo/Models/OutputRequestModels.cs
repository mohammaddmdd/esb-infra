using Newtonsoft.Json;
using Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfo.Models.SubModels;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfo.Models
{
    public class OutputRequest
    {
        [JsonProperty("UserName")]
        public string Username { get; set; }

        [JsonProperty("Password")]
        public string Password { get; set; }

        [JsonProperty("TheCCompany")]
        public TheCCompanyOutputRequest TheCCompany { get; set; }

        public static OutputRequest Create(InputRequest inputRequest, string userName, string password)
        {
            if (inputRequest is null) return null;

            return new OutputRequest()
            {
                Username = userName,
                Password = password,
                TheCCompany = TheCCompanyOutputRequest.Set(inputRequest.NationalCode)
            };
        }
    }
}
