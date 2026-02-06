using Mediator.Ex.Sitaad.Stamp.OfflineRevoke.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Stamp.OfflineRevoke.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
