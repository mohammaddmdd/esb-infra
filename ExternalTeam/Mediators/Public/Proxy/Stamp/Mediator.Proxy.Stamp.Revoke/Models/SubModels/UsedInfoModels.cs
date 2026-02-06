using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Proxy.Stamp.Revoke.Models.SubModels
{
    public class InputUsedInfo
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string StampSerial { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string CustomerNationalId { get; set; }

        [JsonProperty(Required = Required.Always)]        
        public int UsedDateFa { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string CustomerPostalCode { get; set; }

        [JsonProperty(Required = Required.Always)]        
        public int CustomerRegisterBirthDate { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string CustomerMobileNo { get; set; }

        [JsonProperty(Required = Required.Always)]        
        public int CustomerPersonType { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string Comment { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string ContractNumber { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long TypeId { get; set; }
    }    
}
