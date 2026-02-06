using Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfoV2.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
