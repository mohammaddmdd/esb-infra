using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Irma.BaseAgentCustomer.Models.SubModels;

namespace Mediator.Ex.Irma.BaseAgentCustomer.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public long BankId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TableName { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ATMTableInfo ATMTableInfo { get; set; }
    }
}
