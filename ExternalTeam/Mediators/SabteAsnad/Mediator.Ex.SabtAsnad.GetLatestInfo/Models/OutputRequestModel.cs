using Mediator.Ex.SabtAsnad.GetLatestInfo.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.SabtAsnad.GetLatestInfo.Models
{
    public class OutputRequest
    {
        [JsonProperty("UserName")]
        public string UserName { get; set; }

        [JsonProperty("PassWord")]
        public string PassWord { get; set; }

        [JsonProperty("TheCCompany")]
        public TheCCompanyOutputRequest TheCCompany { get; set; }

        internal static OutputRequest Create(InputRequest inputRequest, string userName, string password)
        {
            if (inputRequest == null) return null;

            return new OutputRequest()
            {
                UserName = userName,
                PassWord = password,
                TheCCompany = TheCCompanyOutputRequest.Set(inputRequest.NationalCode)                
            };
        }
    }      
}
