using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquirySpecialByArchiveName.Models.SubModels
{
    public class Data
    {
        [JsonProperty("InquirySpecialByArchiveNameResponse")]
        public InquirySpecialByArchiveNameResponse InquirySpecialByArchiveNameResponse { get; set; }        
    }
}
