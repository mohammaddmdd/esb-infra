using Mediator.Ex.Sitaad.Tax.BankInheritance.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Sitaad.Tax.BankInheritance.Models
{
    public class Response
    {
        [JsonProperty("result")]
        public ResultResponse Result { get; set; }

        [JsonProperty("status")]
        public Status Status { get; set; }
    }
}
