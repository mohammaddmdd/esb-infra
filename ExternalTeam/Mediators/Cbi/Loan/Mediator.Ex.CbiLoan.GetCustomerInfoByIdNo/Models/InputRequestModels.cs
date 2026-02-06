using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.CbiLoan.GetCustomerInfoByIdNo.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره ملی متقاضی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string IDNo { get; set; }

        /// <summary>
        /// کد رهگیری متقاضی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string TraceCD { get; set; }
    }
}
