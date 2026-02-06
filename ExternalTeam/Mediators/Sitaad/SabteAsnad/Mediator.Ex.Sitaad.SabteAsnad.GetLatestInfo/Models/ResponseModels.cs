using Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfo.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.SabteAsnad.GetLatestInfo.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
