using Newtonsoft.Json;

namespace Mediator.Ex.Nix.SabteAsnad.InquirySpecialByArchiveName.Models.SubModels
{
    public class Data
    {
        [JsonProperty("InquirySpecialByArchiveNameResponse")]
        public InquirySpecialByArchiveNameResponse InquiryResponse { get; set; }        
    }
}
