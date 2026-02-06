using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SmartTurn.AddBooking.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد مرکز
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string CenterId { get; set; }

        /// <summary>
        /// شماره همراه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194")]
        public string Mobile { get; set; }

        /// <summary>
        /// شماره تقویم کاری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int DateId { get; set; }

    }
}