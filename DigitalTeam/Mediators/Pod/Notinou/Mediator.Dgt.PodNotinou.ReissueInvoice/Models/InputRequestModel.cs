using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.PodNotinou.ReissueInvoice.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه خواست صدور فاکتور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestId { get; set; }

        /// <summary>
        /// شناسه پروفایل اولیه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع پروفایل اولیه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// آیا مالک کسب و کار هستید یا خیر؟
        /// مقدار پیشفرض true می باشد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }
    }
}
