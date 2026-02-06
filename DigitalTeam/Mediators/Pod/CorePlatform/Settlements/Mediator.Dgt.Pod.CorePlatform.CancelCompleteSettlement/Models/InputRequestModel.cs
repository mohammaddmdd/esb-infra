using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CancelCompleteSettlement.Models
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
        public string SourceToolId { get; set; }

        /// <summary>
        /// نام صاحب حسابی که تسویه به آن واریز می گردد
        /// </summary>
        public string FirstName { get; set; }

        /// <summary>
        /// نام خانوادگی صاحب حسابی که تسویه به آن واریز می گردد
        /// </summary>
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
        public decimal Amount { get; set; }

        /// <summary>
        /// کد ارز
        /// </summary>
        public string Currency { get; set; }

        /// <summary>
        /// نوع ابزار تسویه
        /// </summary>
        public string ToolCode { get; set; }

        /// <summary>
        /// شماره شبا یا سپرده مقصد
        /// </summary>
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
        /// سپرده بازگشت وجه
        /// </summary>
        public string ReturnDepositNumber { get; set; }

        /// <summary>
        /// توکن داتینی
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        /// شماره کد شعبه بانک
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

        public string SettlementType { get; set; }

        [JsonProperty(Required = Required.Always)]
        public DateTime InsertDate { get; set; }
    }
}