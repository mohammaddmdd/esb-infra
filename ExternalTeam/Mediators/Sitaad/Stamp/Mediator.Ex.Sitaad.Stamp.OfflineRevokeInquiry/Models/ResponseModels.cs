using Mediator.Ex.Sitaad.Stamp.OfflineRevokeInquiry.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.OfflineRevokeInquiry.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
