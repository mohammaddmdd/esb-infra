using Newtonsoft.Json;
using Mediator.Ex.Nix.Post.GetToken.Models.SubModels;

namespace Mediator.Ex.Nix.Post.GetToken.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }       
}
