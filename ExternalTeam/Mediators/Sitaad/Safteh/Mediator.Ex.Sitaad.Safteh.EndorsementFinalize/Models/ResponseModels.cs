using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Safteh.EndorsementFinalize.Models.SubModels;

namespace Mediator.Ex.Sitaad.Safteh.EndorsementFinalize.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
// This matches the code search result and project structure.