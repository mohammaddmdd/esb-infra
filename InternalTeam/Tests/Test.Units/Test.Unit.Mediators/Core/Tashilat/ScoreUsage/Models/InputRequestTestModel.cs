using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.Tashilat.ScoreUsage.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// از تاریخ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string FromDate { get; set; }

        /// <summary>
        /// تا تاریخ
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
        /// شماره پرونده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FileNumber { get; set; }

        /// <summary>
        /// کد دسته بندی امتیاز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal DepositLoanType { get; set; }

        /// <summary>
        /// نام دسته بندی امتیاز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositLoanName { get; set; }

        /// <summary>
        /// کد نوع تسهیلات
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal LoanTypeCode { get; set; }

        /// <summary>
        /// مدت باز پرداخت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal ReturnTerm { get; set; }

        /// <summary>
        /// نرخ سود تسهیلات
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal LoanRate { get; set; }

        /// <summary>
        /// مدت سپرده گذاری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal WaitingTerm { get; set; }

        /// <summary>
        /// امتیاز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal Score { get; set; }

        /// <summary>
        /// حداکثر مبلغ تسهیلات
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal MaxLoanAmount { get; set; }

        /// <summary>
        /// مبلغ مبنای محاسبه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public decimal AmountCalculated { get; set; }

        /// <summary>
        /// محل استفاده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Location { get; set; }

        /// <summary>
        /// شناسه تراکنش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TransactionId { get; set; }
    }
}