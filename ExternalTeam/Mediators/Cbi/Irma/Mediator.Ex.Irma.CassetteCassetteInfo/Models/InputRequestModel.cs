using Mediator.Ex.Irma.CassetteCassetteInfo.Models.SubModels;
using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;

namespace Mediator.Ex.Irma.CassetteCassetteInfo.Models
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
