using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByNationalCode.Models.SubModels
{
    public class InquiryByNationalCodeResponse
    {
        [JsonProperty("InquirySpecialByNationalCodeResult")]
        public InquiryByNationalCodeResult InquiryByNationalCodeResult { get; set; }
    }
}
