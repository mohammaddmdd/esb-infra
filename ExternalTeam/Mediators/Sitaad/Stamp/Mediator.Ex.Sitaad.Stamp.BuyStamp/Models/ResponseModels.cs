using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Stamp.BuyStamp.Models.SubModels;

namespace Mediator.Ex.Sitaad.Stamp.BuyStamp.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
