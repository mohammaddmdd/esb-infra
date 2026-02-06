using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.SettlementWithoutConfirm.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نام صاحب حساب
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// نام خانوادگی صاحب حساب
        /// </summary>
        public string LastName { get; set; }

        /// <summary>
        /// نوع ابزار برای تسویه کارت به کارت، ساتنا، پایا
        /// </summary>
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ToolCode { get; set; }

        /// <summary>
        /// شماره ابزاری که تسویه به آن واریز می شود
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationToolId { get; set; }

        /// <summary>
        /// کد صنف (وارد کردن این فیلد یا فیلد بعدی ضروری است)
        /// </summary>
        public string GuildCode { get; set; }

        /// <summary>
        /// مبلغ برداشت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        /// <summary>
        /// شناسه تراکنش یکتا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// کد ارز
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// شرح دلخواه
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// لیست بابت بانک
        /// </summary>
        public string DetailType { get; set; }
        

        /// <summary>
        /// شرح مبدا
        /// </summary>
        public string SourceDescription { get; set; }

        /// <summary>
        ///  شناسه واریز که برای پایا به حساب های شناسه دار کاربردی است
        /// </summary>
        public string PaymentId { get; set; }

        /// <summary>
        /// توکن پادی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PodToken { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ExtraInfo { get; set; }
    }
}