
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName.Models.SubModels
{
    public class InquirySpecialByArchiveNameResponse
    {
        [JsonProperty("InquirySpecialByArchiveNameResult")]
        public InquirySpecialByArchiveNameResult InquiryResult { get; set; }
    }
}
