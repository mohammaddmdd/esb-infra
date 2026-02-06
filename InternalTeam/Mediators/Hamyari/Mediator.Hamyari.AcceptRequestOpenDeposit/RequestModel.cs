using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Hamyari.AcceptRequestOpenDeposit
{
    class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public int RequestVersion { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string SerialNumber { get; set; }
    }
}
