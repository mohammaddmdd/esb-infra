using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.BaseAgent.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {        
        [JsonProperty(Required = Required.Always)]
        public List<BaseAgentInputRequest> BaseAgent { get; set; }
    }
}
