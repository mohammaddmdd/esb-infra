using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.BaseAgentServiceStatus.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<BaseAgentServiceStatusInputRequest> BaseAgentServiceStatus { get; set; }
    }
}
