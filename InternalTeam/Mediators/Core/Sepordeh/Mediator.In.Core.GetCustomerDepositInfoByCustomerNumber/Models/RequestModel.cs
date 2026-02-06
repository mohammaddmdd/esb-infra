using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GetCustomerDepositInfoByCustomerNumber.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string DepositNumberOrIban { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941;NumericString=>1038")]
        public string CustomerNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }
    }
}
