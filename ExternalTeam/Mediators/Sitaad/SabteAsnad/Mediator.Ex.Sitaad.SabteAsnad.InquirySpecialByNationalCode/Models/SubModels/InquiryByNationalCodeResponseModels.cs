
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquirySpecialByNationalCode.Models.SubModels
{
    public class InquiryByNationalCodeResponse
    {
        [JsonProperty("InquirySpecialByNationalCodeResult")]
        public InquiryByNationalCodeResult InquiryByNationalCodeResult { get; set; }

    }
}
