using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquirySpecialByNationalCode.Models.SubModels
{
    public class Data
    {
        [JsonProperty("InquirySpecialByNationalCodeResponse")] 
        public InquiryByNationalCodeResponse InquiryByNationalCodeResponse { get; set; }

    }
}
