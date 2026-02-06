using Newtonsoft.Json;
using Mediator.Ex.Irma.Problem.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Irma.Problem.Models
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
