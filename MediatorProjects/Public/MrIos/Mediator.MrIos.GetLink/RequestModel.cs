using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.MrIos.GetLink
{
    public class RequestModel
    {
        [JsonProperty(Required =Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string AppGroupName { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string UniqueId { get; set; }
        public bool ShouldHashIdentifier { get; set; } = false;
    }
}