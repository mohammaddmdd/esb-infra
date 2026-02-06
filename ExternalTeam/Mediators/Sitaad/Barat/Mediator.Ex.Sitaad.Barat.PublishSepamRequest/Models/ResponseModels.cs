using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Barat.PublishSepamRequest.Models.SubModels;

namespace Mediator.Ex.Sitaad.Barat.PublishSepamRequest.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
