
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquirySpecialByArchiveName.Models.SubModels
{
    public class InquirySpecialByArchiveNameResponse
    {
        [JsonProperty("InquirySpecialByArchiveNameResult")]
        public InquirySpecialByArchiveNameResult InquirySpecialByArchiveNameResult { get; set; }
    }
}
