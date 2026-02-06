using Newtonsoft.Json;
using Mediator.Ex.Chakad.ChequeTransfer.Models.SubModels;

namespace Mediator.Ex.Chakad.ChequeTransfer.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public TransferInputRequest Transfer { get; set; }        
    }
}
