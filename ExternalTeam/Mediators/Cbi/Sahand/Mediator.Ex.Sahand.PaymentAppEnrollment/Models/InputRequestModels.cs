using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sahand.PaymentAppEnrollment.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد پیگیری ارسالی 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(:8)=>1114")]
        public string Trace { get; set; }

        /// <summary>
        /// شناسه دنا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(11:11)=>1114")]
        public string TokenRequestorId { get; set; }

        /// <summary>
        /// شماره منحصر به فرد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:50)=>1114")]
        public string PaymentAppInstanceId { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;Length(:13)=>1114")]
        public string NationalCode { get; set; }

        /// <summary>
        /// اطلاعات دستگاه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string EncDeviceInfo { get; set; }
    }
    
}
