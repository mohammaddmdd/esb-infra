using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Sayah.DeleteFollowCD.Models
{
    public class InputRequest
    {
        [JsonProperty(Required =Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptynumericstring")]
        public string BankCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "nonemptynumericstring")]
        public string FollowCode { get; set; }
    }
}
