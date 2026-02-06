using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.UnBlockAndBlock.Business.Models
{
    public class InputRequest
    {
        /// <summary>
        /// هش کد مسدودی و رفع مسدودی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string HashCode { get; set; }

        /// <summary>
        /// مبلغ رفع مسدودی
        /// </summary>
        public decimal? UnBlockAmount { get; set; }

        /// <summary>
        /// شرح دلخواه
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// متن دلخواه پیامک برای رفع مسدودی
        /// </summary>
        public string UnBlockCustomSmsText { get; set; }

        /// <summary>
        /// شناسه یکتا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// مبلغ مسدودی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal BlockAmount { get; set; }

        /// <summary>
        /// کد ارز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Currency { get; set; }

        /// <summary>
        /// نوع درگاه
        /// </summary>
        public string PaymentTerminalType { get; set; }

        /// <summary>
        /// بعد از پرداخت از درگاه IPG کاربر به این لینک ارسال می‌گردد
        /// </summary>
        public string RedirectUrl { get; set; }

        /// <summary>
        /// درگاه بانکی
        /// </summary>
        public string GateWay { get; set; }

        /// <summary>
        /// عدم ارسال پیامک مسدودی
        /// </summary>
        public bool? NeedSendVerificationSms { get; set; }

        /// <summary>
        /// در صورت ارسال true، کل مقدار ارسالی موجودی منفی فرض میشود
        /// </summary>
        public bool? IsCreditBlockPocket { get; set; }

        /// <summary>
        /// تایید خودکار (قابل استفاده برای مشتریان مجاز)
        /// </summary>
        public bool? AutoVerify { get; set; } = false;

        /// <summary>
        /// نوع گروه مسدودی
        /// </summary>
        public string GroupType { get; set; }
    }
}
