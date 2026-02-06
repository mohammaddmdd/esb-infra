using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Macna.CardInfo.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد پیگیری ارسالی از سمت بانک.	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:8)=>1194;")]
        public int Trace { get; set; }

        /// <summary>
        /// تاریخ فراخوانی وب سرویس	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(8:8)=>1114;PDateTime(yyyyMMdd)=>1207")]
        public string RequestDate { get; set; }

        /// <summary>
        /// کدمکنا		
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(13:13)=>1194;")]
        public long MacnaCode { get; set; }

        /// <summary>
        /// شماره کارت 0 در صورت انصراف از صدور کارت	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:19)=>1114;")]
        public string Pan { get; set; }

        /// <summary>
        /// کد عمل			
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(3:3)=>1114;NumericString=>1194")]
        public string FunctionCode { get; set; }

        /// <summary>
        /// اعتبار کارت به ریال.			
        /// </summary>        
        [JsonConverter(typeof(ESBJsonConverter), "Length(:15)=>1194")]
        public long? Credit { get; set; }

        /// <summary>
        /// تاریخ صدور کارت	
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(8:8)=>1114;PDateTime(yyyyMMdd)=>1207")]
        public string IssueDate { get; set; }

        /// <summary>
        /// تاریخ انقضاء کارت
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "NumericString=>1194;Length(8:8)=>1114;PDateTime(yyyyMMdd)=>1207")]
        public string ExpiryDate { get; set; }
    }
}
