using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.BI.InquiryScore.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// نوع طرح
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long PlanCode { get; set; }

        /// <summary>
        /// تا تاریخ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string ToDate { get; set; }

        /// <summary>
        /// از تاریخ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;PDateTime(yyyy/MM/dd)=>1194")]
        public string FromDate { get; set; }

        /// <summary>
        /// شماره سپرده
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string DepositNumber { get; set; }

        /// <summary>
        /// شماره مشتری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long CustomerNumber { get; set; }

        /// <summary>
        /// نوع باز پرداخت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long ReturnType { get; set; }

        /// <summary>
        /// محاسبه مبلغ مسدودی
        /// </summary>
        public long? BlockAmount { get; set; }

        /// <summary>
        /// مبلغ پایه
        /// </summary>
        public long? BaseAmount { get; set; }

        /// <summary>
        /// مدت باز پرداخت
        /// </summary>
        public long? ReturnTerm { get; set; }

        /// <summary>
        /// مبلغ قسط
        /// </summary>
        public long? InstallmentAmount { get; set; }
    }
}