using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Core.AsnadEtebariRiali.InquiryCustomerCredit.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد بانک مرکزی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CentralBankCode { get; set; }

        /// <summary>
        /// شماره مشتری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CustomerNumber { get; set; }
    }
}