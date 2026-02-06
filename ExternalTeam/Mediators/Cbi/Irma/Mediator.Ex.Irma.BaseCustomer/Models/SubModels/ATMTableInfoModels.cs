using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.BaseCustomer.Models.SubModels
{
    public class ATMTableInfo
    {
        [JsonProperty(Required = Required.Always)]
        public List<BaseCustomerInputRequest> BaseCustomer { get; set; }
    }
}
