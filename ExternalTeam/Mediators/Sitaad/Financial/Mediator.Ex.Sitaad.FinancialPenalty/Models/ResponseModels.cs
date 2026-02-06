using Newtonsoft.Json;
using Mediator.Ex.Sitaad.FinancialPenalty.Models.SubModels;

namespace Mediator.Ex.Sitaad.FinancialPenalty.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
