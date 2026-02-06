using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByNationalCode.Models.SubModels
{
    public class Data
    {
        [JsonProperty("InquirySpecialByNationalCodeResponse")] 
        public InquiryByNationalCodeResponse InquiryByNationalCodeResponse { get; set; }
    }
}
