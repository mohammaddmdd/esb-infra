using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SmartTurn.ConfirmBooking.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد مرکز موردنظر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string CenterId { get; set; }

        /// <summary>
        /// آیدی تقویم کاری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int DateId { get; set; }

        /// <summary>
        /// شماره همراه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Mobile { get; set; }

        /// <summary>
        /// کد نوبت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string QCode { get; set; }
    }
}
