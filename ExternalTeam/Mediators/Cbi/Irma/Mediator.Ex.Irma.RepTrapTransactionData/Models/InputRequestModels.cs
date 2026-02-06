using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Mediator.Ex.Irma.RepTrapTransactionData.Models.SubModels;

namespace Mediator.Ex.Irma.RepTrapTransactionData.Models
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
