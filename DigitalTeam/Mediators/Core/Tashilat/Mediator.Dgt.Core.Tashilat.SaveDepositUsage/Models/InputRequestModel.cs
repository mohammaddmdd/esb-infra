using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Core.Tashilat.SaveDepositUsage.Models
{
    public class InputRequest
    {
        /// <summary>
        /// تاریخ شروع
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string FromDate { get; set; }

        /// <summary>
        /// تاریخ پایان
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string ToDate { get; set; }

        /// <summary>
        /// شماره سپرده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositNumber { get; set; }

        /// <summary>
        /// شماره پرونده یا کارت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FileNumber { get; set; }

        /// <summary>
        /// مقدار استفاده از امتیاز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal UsedAmount { get; set; }

        /// <summary>
        /// کد شعبه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BranchCode { get; set; }

        /// <summary>
        /// ضریب برابری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Rate { get; set; }

        /// <summary>
        /// باقی مانده امتیاز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal RemainingAmount { get; set; }

        /// <summary>
        /// 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal UsedAverageAmount { get; set; }

        /// <summary>
        /// مبلغ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Amount { get; set; }

        /// <summary>
        /// مدت باز پرداخت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ReturnTerm { get; set; }

        /// <summary>
        /// نرخ استاندارد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal StandardRate { get; set; }

        /// <summary>
        /// نحوه نگهداری امتیاز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ScoreStorageType { get; set; }

        /// <summary>
        /// باقی مانده امتیازبا ضریب
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal RemainingWithRate { get; set; }

        /// <summary>
        /// شناسه تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
    }
}