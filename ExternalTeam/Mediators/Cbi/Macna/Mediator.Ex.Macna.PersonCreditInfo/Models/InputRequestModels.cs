using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Macna.PersonCreditInfo.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد پیگیری ارسالی از سمت بانک.	
        /// </summary>        
        public long? Trace { get; set; }

        /// <summary>
        /// کدملی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(10:10)=>1114;NumericString=>1194")]
        public string  NationalCode { get; set; }
    }
}
