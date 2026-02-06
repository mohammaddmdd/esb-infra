using Mediator.Ex.Sitaad.SabteAsnad.InquirySpecialByArchiveName.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.InquirySpecialByArchiveName.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
