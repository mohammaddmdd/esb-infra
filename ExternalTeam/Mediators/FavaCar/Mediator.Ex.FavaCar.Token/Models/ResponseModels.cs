using Mediator.Ex.FavaCar.Token.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.FavaCar.Token.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("success")]
        public bool Success { get; set; }
    }
}
