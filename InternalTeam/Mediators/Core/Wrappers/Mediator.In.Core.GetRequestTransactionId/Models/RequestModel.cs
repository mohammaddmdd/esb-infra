using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.GetRequestTransactionId.Models
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string TransactionId { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "NumericString")]
        public string TransactionKind { get; set; }
    }
}
