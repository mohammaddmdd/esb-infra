using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.RayanMehrRegisterTopup
{
    internal class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public long ReferenceId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyNumericStringConverter))]
        public string MobileNumber { get; set; }
        public string NationalCode { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int Amount { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int ProductId { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string UserTid { get; set; }
    }
}
