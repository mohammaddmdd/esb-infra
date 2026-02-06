using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SmartTurn.CancelBooking.Models
{
    public class InputRequest
    {
        /// <summary>
        /// تاریخ نوبت		
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string QueueDate { get; set; }

        /// <summary>
        /// آیدی مرکز	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string CenterId { get; set; }

        /// <summary>
        /// شماره همراه		
        /// </summary>        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;NumericString=>1194;")]
        public string Mobile { get; set; }

        /// <summary>
        /// کد نوبت	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public int QCode { get; set; }
    }
}
