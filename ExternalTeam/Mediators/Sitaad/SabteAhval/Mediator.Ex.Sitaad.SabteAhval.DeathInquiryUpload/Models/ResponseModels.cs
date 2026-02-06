using Mediator.Ex.Sitaad.SabteAhval.DeathInquiryUpload.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAhval.DeathInquiryUpload.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
