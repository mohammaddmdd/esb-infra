using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.RayanMehrIsProductAvailable
{
    internal class Request
    {
        [JsonProperty(Required = Required.Always)]
        public int ProductId { get; set; }
    }
}
