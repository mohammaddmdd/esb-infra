using Mediator.Ex.Sitaad.Gomrok.WS97.Models.Submodels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS97.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }

        [JsonProperty("warnings")]
        public string Warnings { get; set; }
    }
}
