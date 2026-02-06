using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIDNoVC.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره ملی سرپرست	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string PIDNo { get; set; }

        /// <summary>
        /// شماره ملی فرزند	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string CIDNo { get; set; }

        /// <summary>
        /// کد رهگیری متقاضی	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string TraceCD { get; set; }
    }
}
