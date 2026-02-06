using Mediator.Ex.Irma.Proxy.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.Proxy.Models
{
    public class InputRequest
    {
        [JsonProperty(Required = Required.Always)]
        public long BankId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TableName { get; set; }

        [JsonProperty(Required = Required.Always)]
        public ATMTableInfoInputRequest ATMTableInfo { get; set; }
    }
}
