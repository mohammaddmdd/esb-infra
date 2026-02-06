using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.VerifySatna
{
    public class VerifySatnaRequest
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
        public bool IsAsync { get; set; }
        public bool OtherDBChecked { get; set; }

	}
}
