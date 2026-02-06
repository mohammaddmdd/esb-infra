using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquirySpecialByName.Models.SubModels
{
    public class Data
    {
        [JsonProperty("InquirySpecialByNameResponse")]
        public InquirySpecialByNameResponse InquirySpecialByNameResponse { get; set; }
    }
}
