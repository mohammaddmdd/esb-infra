using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.BlockCredit.Models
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
        /// مبلغ مسدودی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        /// <summary>
        /// کد ارز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Currency { get; set; }

        /// <summary>
        /// نوع در گاه
        /// </summary>
        public string PaymentTerminalType { get; set; }

        /// <summary>
        /// لینگ بازگشت کاربر بعد از پرداخت از درگاه IPG
        /// </summary>
        public string RedirectUrl { get; set; }

        /// <summary>
        /// درگاه بانکی
        /// </summary>
        public string Gateway { get; set; }

        /// <summary>
        /// پیامک مسدودی ارسال شود؟
        /// </summary>
        public bool? NeedSendVerificationSms { get; set; }

        /// <summary>
        /// کل مقدار ارسالی موجودی منفی فرض شود؟
        /// </summary>
        public bool? IsCreditBlockPocket { get; set; }

        /// <summary>
        /// شرح سند (برای مشتریان مجاز)
        /// </summary>
        public string DocumentDescription { get; set; }

        /// <summary>
        /// تایید خودکار
        /// </summary>
        public bool? AutoVerify { get; set; }

        /// <summary>
        /// نوع گروه مسدودی
        /// </summary>
        public string GroupType { get; set; }

        /// <summary>
        /// متادیتای مسدودی
        /// </summary>
        public string Metadata { get; set; }
    }
}
