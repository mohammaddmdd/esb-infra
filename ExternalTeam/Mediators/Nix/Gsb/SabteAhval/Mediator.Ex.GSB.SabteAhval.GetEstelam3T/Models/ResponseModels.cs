using Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.GSB.SabteAhval.GetEstelam3T.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
