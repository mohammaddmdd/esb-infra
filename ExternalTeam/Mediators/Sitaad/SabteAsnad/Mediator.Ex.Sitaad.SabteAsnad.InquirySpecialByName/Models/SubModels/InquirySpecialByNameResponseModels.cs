using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquirySpecialByName.Models.SubModels
{
    public class InquirySpecialByNameResponse
    {
        [JsonProperty("InquirySpecialByNameResult")]
        public InquirySpecialByNameResult InquirySpecialByNameResult { get; set; }
    }
}
