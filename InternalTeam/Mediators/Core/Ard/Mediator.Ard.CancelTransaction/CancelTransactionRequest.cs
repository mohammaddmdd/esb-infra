using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ard.CancelTransaction
{
    class CancelTransactionRequest
    {
        [JsonProperty(Required = Required.Always)]
        public string TokenId { get; set; }
    }
}