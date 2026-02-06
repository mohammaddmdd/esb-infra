using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.IsApproveTransferScore
{
   public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString")]
        public string Identifier { get; set; }

        [JsonProperty(Required = Required.Always)]
        public bool IsApprove { get; set; }
    }
}
