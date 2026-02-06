using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.DeleteCustomer.Models
{
    public class InputRequest
    {

        [JsonProperty(Required = Required.Always)]
        public Customer Customer { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestInfo { get; set; }
    }

    public class Customer
    {
        [JsonProperty(Required = Required.Always)]
        public int CustomerType { get; set; }


        [JsonProperty(Required = Required.Always)]
        public int Gender { get; set; }


        [JsonProperty(Required = Required.Always)]
        public long IdCheque { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string NationalId { get; set; }


        [JsonProperty(Required = Required.Always)]
        public int PersonType { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ShahabId { get; set; }
    }
}
