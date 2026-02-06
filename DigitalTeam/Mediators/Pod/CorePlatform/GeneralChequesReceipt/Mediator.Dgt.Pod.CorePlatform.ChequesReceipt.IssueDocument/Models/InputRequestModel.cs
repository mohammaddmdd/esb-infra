using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.ChequesReceipt.IssueDocument.Models
{
    public class InputRequest
    {
        /// <summary>
        /// مبلغ چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long Amount { get; set; }

        /// <summary>
        /// شبای مقصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationIban { get; set; }

        /// <summary>
        /// شبای مبدا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceIban { get; set; }

        /// <summary>
        /// شناسه صیادی چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SayadId { get; set; }

        /// <summary>
        /// شناسه تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }


        /// <summary>
        /// شناسه واریز
        /// </summary>
        public string TransferBillNumber { get; set; }

    }
}
