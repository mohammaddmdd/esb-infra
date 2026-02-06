using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.PodSettlementIssueDoc.IbanInquiryResult.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه کاربری
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// توکن پادی
        /// </summary>
        public string PodToken { get; set; }

        /// <summary>
        /// شماره شبا مبدا
        /// </summary>
        public string SourceIban { get; set; }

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
        public string Currency { get; set; }

        /// <summary>
        /// نوع ابزار برای تسویه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ToolCode { get; set; }

        /// <summary>
        /// شماره ابزار تسویه مقصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationToolId { get; set; }

        /// <summary>
        /// شرح دلخواه
        /// </summary>
        public string Description { get; set; }



        /// <summary>
        /// شناسه تراکنش یکتا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }//TODO: UniqueId


        /// <summary>
        /// شناسه واریز
        /// </summary>
        public string PaymentId { get; set; }

        /// <summary>
        /// شرح مبدا
        /// </summary>
        public string SourceDescription { get; set; }


        /// <summary>
        /// شناسه تراکنش ارسالی از پاد
        /// </summary>
        /// 
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OriginalTransactionId { get; set; } //TODO: PodTransactionId

        /// <summary>
        /// شناسه تراکنش تولیدی از ESB
        /// </summary>
        public string EsbTransactionId { get; set; } //TODO: Need to Clear Prop

        /// <summary>
        /// شماره پیگیری
        /// </summary>
        public string EndToEndId { get; set; }

        /// <summary>
        /// سپرده بازگشت وجه
        /// </summary>
        public string ReturnDepositNumber { get; set; }

        /// <summary>
        ///بابت بانک
        /// </summary>
        /// 
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DetailType { get; set; }

    }
}
