using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.EnableMandate.Models
{
    public class RequestModel
    {
        [JsonProperty(Required =Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>2941")]
        public string MandateRequestId { get; set; }

        public string EnableReason { get; set; }
    }
}
