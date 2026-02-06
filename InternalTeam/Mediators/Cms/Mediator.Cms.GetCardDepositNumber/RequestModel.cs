using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Cms.GetCardDepositNumber
{
    class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CardNumber { get; set; }
    }
}
