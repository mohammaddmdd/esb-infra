using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.BaseTerminal.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<BaseTerminalInputRequest> BaseTerminal { get; set; }
    }
}
