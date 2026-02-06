using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sahand.TokenKeyReplenishment.Models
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
        /// شناسه نشانه تولید شده در سامانه سهند است که به ازای هر دنا یکتاست.
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:50)=>1114")]
        public string TokenUniqueReference { get; set; }

        /// <summary>
        /// آخرینATCاستفاده شده از لیست کلیدهای یکبار مصرف قبلی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string EncLastAtc { get; set; }
    }
}
