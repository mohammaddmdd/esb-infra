using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Podium.InquiryInsuredName.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه قبض
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BillId { get; set; }

        /// <summary>
        /// شناسه پزداخت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PaymentId { get; set; }
    }
}