using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.BaseAgentStatus.Models.SubModels
{
    public class ATMTableInfo
    {
        [JsonProperty(Required = Required.Always)]
        public List<BaseAgentStatusInputRequest> BaseAgentStatus { get; set; }
    }
}
