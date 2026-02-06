using Newtonsoft.Json;
using System.Collections.Generic;
namespace Mediator.Ex.Irma.EventLastPayment.Models.SubModels
{
    public class ATMTableInfoInputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public List<EventLastPaymentInputRequest> EventLastPayment { get; set; }
    }
}
