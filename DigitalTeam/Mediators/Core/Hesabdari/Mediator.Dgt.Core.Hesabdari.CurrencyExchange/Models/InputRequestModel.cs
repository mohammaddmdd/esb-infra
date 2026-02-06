using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Core.Hesabdari.CurrencyExchange.Models
{
    public class InputRequest
    {
        /// <summary>
        /// مبلغ
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1038")]
        public string FromAmount { get; set; }

        /// <summary>
        /// ارز مبدا
        /// </summary>

        public string FromSwiftCode { get; set; }

        /// <summary>
        /// ارز مقصد
        /// </summary>
        public string ToSwiftCode { get; set; }

        /// <summary>
        /// نرخ تبدیل ارز مبدا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1038")]
        public string FromExchangeRate { get; set; }

        /// <summary>
        /// نرخ تبدیل ارز مقصد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1038")]
        public string ToExchangeRate { get; set; }

    }
}