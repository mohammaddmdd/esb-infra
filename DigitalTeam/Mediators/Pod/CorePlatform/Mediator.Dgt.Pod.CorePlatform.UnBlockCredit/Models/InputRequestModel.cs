using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockCredit.Models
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
        /// کد مسدودی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string HashCode { get; set; }

        /// <summary>
        /// مبلغ مورد نظر جهت رفع انسداد جزئی
        /// </summary>
        public decimal? Amount { get; set; }

        /// <summary>
        /// شرح دلخواه
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// متن دلخواه پیامگ
        /// </summary>
        public string CustomSmsText { get; set; }

     
    }
}
