using Newtonsoft.Json;
using Mediator.Ex.Chakad.ChequeBlock.Models.SubModels;

namespace Mediator.Ex.Chakad.ChequeBlock.Models
{
    public class InputRequest
    {
            [JsonProperty(Required = Required.Always)]
            public BlockChequeInputRequest BlockCheque { get; set; }
            public SignInputRequest Sign { get; set; }
    }
}
