using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Test.Unit.Mediators.Core.Sepordeh.FileOperationSummaryReport.Models
{
    public class InputRequestTest
    {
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
        /// کد پیگیری فایل
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Identifier { get; set; }
    }
}