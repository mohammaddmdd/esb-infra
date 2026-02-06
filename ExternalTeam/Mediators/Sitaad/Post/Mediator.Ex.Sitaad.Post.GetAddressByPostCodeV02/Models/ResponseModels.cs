
using Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Post.GetAddressByPostCodeV02.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
