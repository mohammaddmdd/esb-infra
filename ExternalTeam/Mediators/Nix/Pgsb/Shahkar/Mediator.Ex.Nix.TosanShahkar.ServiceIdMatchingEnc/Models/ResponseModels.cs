using Newtonsoft.Json;
using Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Models.SubModels;

namespace Mediator.Ex.Nix.TosanShahkar.ServiceIdMatchingEnc.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public ResponseStatus Status { get; set; }
    }
}
