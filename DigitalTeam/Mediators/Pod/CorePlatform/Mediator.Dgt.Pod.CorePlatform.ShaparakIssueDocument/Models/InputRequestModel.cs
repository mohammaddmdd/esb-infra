using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.ShaparakIssueDocument.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره حساب مبدا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceDepositNumber { get; set; }

        /// <summary>
        /// مبلغ تراکنش	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        /// <summary>
        /// شماره ترمینالی که تراکنش روی آن انجام می شود
        /// </summary>
        public string Terminal { get; set; }

        /// <summary>
        /// شماره یکتا تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }

        /// <summary>
        /// شماره کارت انجام دهنده تراکنش
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(:16)=>1114")]
        public string CardNumber { get; set; }

        /// <summary>
        /// روز کاری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string WorkingDate { get; set; }

        /// <summary>
        /// کد پیگیری
        /// </summary>
        public string TraceCode { get; set; }

        /// <summary>
        /// شناسه بانک پذیرنده
        /// </summary>
        public string MerchantBankId { get; set; }

        /// <summary>
        /// کد شعبه ای که در آن تراکنش اتفاق افتاده است
        /// </summary>
        public int? BranchCode { get; set; }

        /// <summary>
        /// کد نوع ارز
        /// </summary>
        public string CurrencyCode { get; set; }

        /// <summary>
        /// تاریخ محلی تراکنش
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string LocalTransactionDate { get; set; }

        /// <summary>
        /// زمان محلی تراکنش
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "DateTime(HH:mm:ss)=>1882")]
        public string LocalTransactionTime { get; set; }

        /// <summary>
        /// کد نوع پایانه
        /// </summary>
        public string TerminalTypeCode { get; set; }

        /// <summary>
        /// کد دو رقمی بانک پذیرنده
        /// </summary>
        public int? BankCode { get; set; }

        /// <summary>
        /// اطلاعات کارت دوم
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(:16)=>1114")]
        public string SecondCardInfo { get; set; }

        /// <summary>
        /// شناسه بانک صادر کننده
        /// </summary>
        public int? DestinationBankId { get; set; }

        /// <summary>
        /// متادیتا سند
        /// </summary>
        public string DocumentExtraInfo { get; set; }

        /// <summary>
        /// متادیتا بند سند
        /// </summary>
        public string DocumentItemExtraInfo { get; set; }

        /// <summary>
        /// شرح تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Description { get; set; }

        /// <summary>
        /// شماره حساب مقصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationDepositNumber { get; set; }

        /// <summary>
        /// شرح بند سند مبدا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SourceDocumentItemDescription { get; set; }

        /// <summary>
        /// شرح بند سند مقصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DestinationDocumentItemDescription { get; set; }

        /// <summary>
        /// نوع تراکنش
        /// </summary>
        public int? TransactionType { get; set; }

        /// <summary>
        /// نوع بند سند
        /// </summary>
        public int? TransactionTypeCodes { get; set; }
    }
}
