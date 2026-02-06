using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SmartTurn.GetCalendar.Models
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
        /// شناسه خدمت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ServiceId { get; set; }
    }
}
