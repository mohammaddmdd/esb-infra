using Mediator.Ex.Sitaad.Refahi.GetToken.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Refahi.GetToken.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
