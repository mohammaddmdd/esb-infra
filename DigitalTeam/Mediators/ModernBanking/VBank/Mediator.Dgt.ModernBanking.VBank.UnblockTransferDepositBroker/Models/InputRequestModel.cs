using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.ModernBanking.VBank.UnblockTransferDepositBroker.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه یکتای درخواست
        /// </summary>
        public long? UniqueNumber { get; set; }

        /// <summary>
        /// شماره سپرده
        /// </summary>
        public string DepositNumber { get; set; }

        /// <summary>
        /// شماره شبا
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "IsIBAN=>1194")]
        public string Iban { get; set; }

        /// <summary>
        /// شماره سپرده مقصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationDepositNumber { get; set; }

        /// <summary>
        /// کد ملی
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;")]
        public string NationalCode { get; set; }

        /// <summary>
        /// شماره فعالیت کارگزاری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ActionNumber { get; set; }

        /// <summary>
        /// مبلغ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        /// <summary>
        /// توضیحات
        /// </summary>
        public string Comment { get; set; }

        /// <summary>
        /// شناسه یکتای کارگزاری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// شناسه پرداخت قبض
        /// </summary>
        public string BillPaymentId { get; set; }

        /// <summary>
        /// رفع مسدودی مبالغ باقیمانده مسدود شده
        /// </summary>
        public bool? IsUnblockRemainAmount { get; set; }
    }
}