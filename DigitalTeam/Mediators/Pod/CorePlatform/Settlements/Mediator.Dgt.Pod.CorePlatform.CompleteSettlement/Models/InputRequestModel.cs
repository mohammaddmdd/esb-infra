using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CompleteSettlement.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه کاربری
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// شماره حساب مبدا
        /// </summary>
        public string SourceDepositNumber { get; set; }

        /// <summary>
        /// شماره شبا مبدا
        /// </summary>
        public string SourceIban { get; set; }

        /// <summary>
        /// شماره کارت مبدا
        /// </summary>
        public string SourceCardNumber { get; set; }

        /// <summary>
        /// نام صاحب حسابی که تسویه به آن واریز می گردد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FirstName { get; set; }

        /// <summary>
        /// نام خانوادگی صاحب حسابی که تسویه به آن واریز می گردد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string LastName { get; set; }

        /// <summary>
        /// کد صنفی کسب و کار
        /// </summary>
        public string GuildCode { get; set; }

        /// <summary>
        /// شناسه کیف پول
        /// </summary>
        public string Wallet { get; set; }

        /// <summary>
        /// مبلغ برداشت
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
        /// نوع ابزار تسویه
        /// </summary>
        //[JsonProperty(Required = Required.Always)]
        //[JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ToolCode { get; set; }

        /// <summary>
        /// شماره شبا یا سپرده مقصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationToolId { get; set; }

        /// <summary>
        /// شرح دلخواه
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// ارسال پیامک تایید
        /// </summary>
        public bool? SendSms { get; set; }

        /// <summary>
        /// شناسه تراکنش یکتا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// شناسه واریز
        /// </summary>
        public string PaymentId { get; set; }

        /// <summary>
        /// تسویه دو مرحله ای
        /// </summary>
        public bool? VerificationNeeded { get; set; }

        /// <summary>
        /// تایید یا عدم تایید خودکار تسویه
        /// </summary>
        public bool? AutoVerify { get; set; }

        /// <summary>
        /// شناسه واریز یکتا
        /// </summary>
        public string UniqueId { get; set; }

        /// <summary>
        /// سپرده بازگشت وجه
        /// </summary>
        public string ReturnDepositNumber { get; set; }

        /// <summary>
        /// شماره شعبه
        /// </summary>
        public string BranchCode { get; set; }

        /// <summary>
        /// توکن پادی
        /// </summary>
        public string PodToken { get; set; }

        /// <summary>
        /// لیست بابت بانک
        /// </summary>
        public string DetailType { get; set; }

        /// <summary>
        /// شرح مبدا
        /// </summary>
        public string SourceDescription { get; set; }

        /// <summary>
        /// 
        /// </summary>
        public string ExtraInfo { get; set; }
    }
}