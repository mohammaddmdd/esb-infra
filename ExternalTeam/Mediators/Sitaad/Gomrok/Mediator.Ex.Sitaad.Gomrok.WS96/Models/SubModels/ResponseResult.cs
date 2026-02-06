
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Gomrok.WS96.Models.Submodels
{
    public class ResponseResult
    {
        [JsonProperty("data")]
        public Data Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
