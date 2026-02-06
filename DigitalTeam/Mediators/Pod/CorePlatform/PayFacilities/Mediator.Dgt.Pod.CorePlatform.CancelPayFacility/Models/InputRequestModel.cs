using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CancelPayFacility.Models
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

        public DateTime? InsertDate { get; set; }

        /// <summary>
        /// مبلغ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        /// <summary>
        /// شناسه کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string UserId { get; set; }

        /// <summary>
        /// توضیحات
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// متا دیتا سند
        /// </summary>
        public string ExtraInfo { get; set; }

        /// <summary>
        /// حساب بانک
        /// </summary>
        public string BankAccount { get; set; }

        /// <summary>
        /// نوع پرداخت قسط
        /// </summary>
        public string FacilityType { get; set; }
    }
}