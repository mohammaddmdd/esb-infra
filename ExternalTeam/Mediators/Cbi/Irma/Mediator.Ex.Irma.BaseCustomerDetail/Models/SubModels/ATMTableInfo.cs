using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.BaseCustomerDetail.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<BaseCustomerDetailInputRequest> BaseCustomerDetail { get; set; }
    }
}
