using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Gomrok.WS93.Models.SubModels;

namespace Mediator.Ex.Sitaad.Gomrok.WS93.Models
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
