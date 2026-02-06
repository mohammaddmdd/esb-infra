using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquiryTopManager.Models.SubModels
{
    public class Data
    {
        [JsonProperty("Result")] 
        public ResponseResult Result { get; set; }

        [JsonProperty("TheCCompany")]
        public TheCCompanyResponse TheCCompany { get; set; }
    }
}
