using Mediator.Ex.Sitaad.VezaratKar.DecileRankV2.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.VezaratKar.DecileRankV2.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
