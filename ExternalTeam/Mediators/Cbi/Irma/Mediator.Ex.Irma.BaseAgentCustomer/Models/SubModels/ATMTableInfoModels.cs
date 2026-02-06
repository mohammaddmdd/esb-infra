using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.BaseAgentCustomer.Models.SubModels
{
    public class ATMTableInfo
    {
        [JsonProperty(Required = Required.Always)]
        public List<BaseAgentCustomerInputRequest> BaseAgentCustomer { get; set; }
    }
}
