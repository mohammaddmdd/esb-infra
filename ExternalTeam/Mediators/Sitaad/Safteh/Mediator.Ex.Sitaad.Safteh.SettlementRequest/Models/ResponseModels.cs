using Mediator.Ex.Sitaad.Safteh.SettlementRequest.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Safteh.SettlementRequest.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}