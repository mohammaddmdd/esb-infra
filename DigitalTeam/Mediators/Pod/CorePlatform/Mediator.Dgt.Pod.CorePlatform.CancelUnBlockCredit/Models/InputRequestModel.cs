using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CancelUnBlockCredit.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره یکتا تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// RequestTransactionId
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestTransactionId { get; set; }

        /// <summary>
        /// شناسه رفع مسدودی
        /// </summary>
        public string UnBlockId { get; set; }

        /// <summary>
        /// کد مسدودی
        /// </summary>
        public string HashCode { get; set; }

        /// <summary>
        /// مبلغ مورد نظر جهت رفع انسداد جزئی
        /// </summary>
        public decimal? Amount { get; set; }

        [JsonProperty(Required = Required.Always)]
        public DateTime InsertDate { get; set; }
    }
}
