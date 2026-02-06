using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.CreateLegalCustomerAddress
{
    public class RequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string PostalCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long CustomerNumber { get; set; }
        public string PhoneNo { get; set; }

        [JsonProperty(Required = Required.Always)]
        public AddressType AddressType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ProvinceCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]

        public string CityCode { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Street { get; set; }
        public string Alley { get; set; }

        [JsonProperty(Required = Required.Always)]
        public int Plaque { get; set; }
        public int floor { get; set; }
        public int Unit { get; set; }

    }

    public enum AddressType
    {
        LEGAL_FACTORY_ADDRESS,
        LEGAL_ADDRESS
    }
}
