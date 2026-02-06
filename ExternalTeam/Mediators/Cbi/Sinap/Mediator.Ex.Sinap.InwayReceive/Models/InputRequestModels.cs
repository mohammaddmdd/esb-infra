using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sinap.InwayReceive.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کدرهگیری		
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string TrackingCode { get; set; }

        /// <summary>
        /// تاریخ دریافت			
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string ReceivingDate { get; set; }
    }
}
