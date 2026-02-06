using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Barat.EndorsementRequest.SubModels;

namespace Mediator.Ex.Sitaad.Barat.EndorsementRequest.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
