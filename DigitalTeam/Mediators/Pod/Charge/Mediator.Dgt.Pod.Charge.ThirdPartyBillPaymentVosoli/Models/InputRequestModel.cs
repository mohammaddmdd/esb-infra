
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;


namespace Mediator.Dgt.Pod.Charge.ThirdPartyBillPaymentVosoli.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه قبض
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BillId { get; set; }

        /// <summary>
        /// شناسه پرداخت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PaymentId { get; set; }
    }
}
