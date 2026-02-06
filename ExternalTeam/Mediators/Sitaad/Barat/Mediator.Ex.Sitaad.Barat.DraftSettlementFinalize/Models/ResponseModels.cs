using Mediator.Ex.Sitaad.Barat.DraftSettlementFinalize.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Barat.DraftSettlementFinalize.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResponseResult Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}