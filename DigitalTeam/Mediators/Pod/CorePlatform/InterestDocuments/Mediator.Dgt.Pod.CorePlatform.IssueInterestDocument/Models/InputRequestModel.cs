using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.IssueInterestDocument.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه تراکنش یکتا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// نوع تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionType { get; set; }

        /// <summary>
        /// توضیحات مبدا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceDescription { get; set; }

        /// <summary>
        /// توضیحات مقصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationDescription { get; set; }

        /// <summary>
        /// مبدا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceDepositNumber { get; set; }

        /// <summary>
        /// مقصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationDepositNumber { get; set; }

        /// <summary>
        /// مبلغ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        /// <summary>
        /// بابت عملیات مالی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DetailType { get; set; }
    }
}