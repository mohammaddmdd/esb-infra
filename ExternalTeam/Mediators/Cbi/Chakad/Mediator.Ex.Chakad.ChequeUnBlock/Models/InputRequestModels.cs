using Mediator.Ex.Chakad.ChequeUnBlock.Models.SubModels;
using Newtonsoft.Json;

namespace Mediator.Ex.Chakad.ChequeUnBlock.Models
{
    public class InputRequest
    {
        public SignInputRequest Sign { get; set; }

        [JsonProperty(Required = Required.Always)]
        public UnblockChequeInputRequest UnblockCheque { get; set; }
    }
}
