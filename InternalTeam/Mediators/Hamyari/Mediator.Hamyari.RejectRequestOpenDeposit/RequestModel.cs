using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
 

namespace Mediator.Hamyari.RejectRequestOpenDeposit
{
    class RequestModel
    {
        public string comment { get; set; }
        [JsonProperty(Required = Required.Always)]
        public int requestVersion { get; set; }
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(NonEmptyStringConverter))]
        public string serialNumber { get; set; }
        public string commentForCustomer { get; set; }

    }
}
