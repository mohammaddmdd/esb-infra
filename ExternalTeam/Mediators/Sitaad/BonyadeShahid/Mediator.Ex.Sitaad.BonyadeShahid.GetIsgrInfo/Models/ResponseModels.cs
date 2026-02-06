using Mediator.Ex.Sitaad.BonyadeShahid.GetIsgrInfo.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.BonyadeShahid.GetIsgrInfo
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
