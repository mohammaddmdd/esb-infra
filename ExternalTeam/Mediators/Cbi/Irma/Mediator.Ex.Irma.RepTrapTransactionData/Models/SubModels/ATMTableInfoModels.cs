using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Ex.Irma.RepTrapTransactionData.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<RepTrapTransactionDataInputRequest> RepTrapTransactionData { get; set; }
    }
}
