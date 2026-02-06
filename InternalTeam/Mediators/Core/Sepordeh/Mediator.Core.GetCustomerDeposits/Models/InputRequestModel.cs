using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Core.GetCustomerDeposits.Models
{
    public class InputRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString")]
        public string CustomerNumber { get; set; }

        public string DepositNumber { get; set; }

        public string CurrencySwiftCode { get; set; }

        public string DepositTypeNumber { get; set; }

        public string DepositState { get; set; }

        public string DepositTypeTitle { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)")]
        public string Date { get; set; }

        [JsonConverter(typeof(ESBJsonConverter), "DateTime(hh:mm)")]
        public string Time { get; set; }
    }
}
