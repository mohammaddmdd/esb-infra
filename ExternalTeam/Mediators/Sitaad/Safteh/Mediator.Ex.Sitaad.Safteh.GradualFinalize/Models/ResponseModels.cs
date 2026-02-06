using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Safteh.GradualFinalize.Models.SubModels;

namespace Mediator.Ex.Sitaad.Safteh.GradualFinalize.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}