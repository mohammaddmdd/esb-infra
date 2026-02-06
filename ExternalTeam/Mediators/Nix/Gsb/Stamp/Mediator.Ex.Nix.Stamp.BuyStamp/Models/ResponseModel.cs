using Mediator.Ex.Nix.Stamp.BuyStamp.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Stamp.BuyStamp.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
