using Newtonsoft.Json;

namespace Mediator.Ex.Nix.Gomrok.WS93.Models.SubModels
{
    public class ResponseResult
    {
        [JsonProperty("data")]
        public DataModel Data { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
