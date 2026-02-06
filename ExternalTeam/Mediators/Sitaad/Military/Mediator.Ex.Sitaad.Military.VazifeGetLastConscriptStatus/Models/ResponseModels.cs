using Newtonsoft.Json;
using Mediator.Ex.Sitaad.Military.VazifeGetLastConscriptStatus.Models.SubModels;

namespace Mediator.Ex.Sitaad.Military.VazifeGetLastConscriptStatus.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
