using Newtonsoft.Json;
using Mediator.Ex.Nix.Transport.TokenV3.Models.SubModels;

namespace Mediator.Ex.Nix.Transport.TokenV3.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
