using Mediator.Ex.Sitaad.Sama.SearchPersonEffectiveStatus.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Sama.SearchPersonEffectiveStatus.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
