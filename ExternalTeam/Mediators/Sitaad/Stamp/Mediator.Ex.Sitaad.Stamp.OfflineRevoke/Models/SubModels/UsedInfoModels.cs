using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sitaad.Stamp.OfflineRevoke.Models.SubModels
{
    public class UsedInfoInputRequest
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
    
    public class UsedInfoOutputRequest
    {
        [JsonProperty("stampSerial")]
        public string StampSerial { get; set; }

        [JsonProperty("customerNationalID")]
        public string CustomerNationalId { get; set; }

        [JsonProperty("usedDateFa")]
        public int UsedDateFa { get; set; }

        [JsonProperty("customerPostalCode")]
        public string CustomerPostalCode { get; set; }

        [JsonProperty("customerRegisterBirthDate")]
        public int CustomerRegisterBirthDate { get; set; }

        [JsonProperty("customerMobileNo")]
        public string CustomerMobileNo { get; set; }

        [JsonProperty("customerPersonType")]
        public int CustomerPersonType { get; set; }

        [JsonProperty("comment")]
        public string Comment { get; set; }

        [JsonProperty("contractNumber")]
        public string ContractNumber { get; set; }

        [JsonProperty("typeID")]
        public long TypeId { get; set; }

        public static UsedInfoOutputRequest Set(UsedInfoInputRequest inputRequest)
        {
            if (inputRequest is null)
                return null;

            return new UsedInfoOutputRequest
            {
                CustomerRegisterBirthDate = inputRequest.CustomerRegisterBirthDate,
                CustomerNationalId = inputRequest.CustomerNationalId,
                CustomerPersonType = inputRequest.CustomerPersonType,
                CustomerPostalCode = inputRequest.CustomerPostalCode,
                CustomerMobileNo = inputRequest.CustomerMobileNo,
                ContractNumber = inputRequest.ContractNumber,
                StampSerial = inputRequest.StampSerial,
                UsedDateFa = inputRequest.UsedDateFa,
                Comment = inputRequest.Comment,
                TypeId = inputRequest.TypeId,
            };
        }
    }
}
