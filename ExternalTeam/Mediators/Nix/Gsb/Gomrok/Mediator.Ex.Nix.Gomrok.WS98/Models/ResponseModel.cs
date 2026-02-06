using Newtonsoft.Json;
using Mediator.Ex.Nix.Gomrok.WS98.Models.SubModels;

namespace Mediator.Ex.Nix.Gomrok.WS98.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }

        [JsonProperty("warnings")]
        public string Warnings { get; set; }
    }
}
