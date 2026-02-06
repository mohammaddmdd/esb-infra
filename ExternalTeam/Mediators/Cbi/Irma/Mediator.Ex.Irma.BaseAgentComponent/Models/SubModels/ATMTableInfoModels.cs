using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.BaseAgentComponent.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<BaseAgentComponentInputRequest> BaseAgentComponent { get; set; }
    }
}
