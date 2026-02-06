using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Stamp.Revoke.Models.SubModels;

namespace Mediator.Ex.Sitaad.Stamp.Revoke.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
