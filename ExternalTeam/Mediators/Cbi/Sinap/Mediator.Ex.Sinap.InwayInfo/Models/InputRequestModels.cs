using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sinap.InwayInfo.Models
{
    public class InputRequest
    {
        /// <summary>
        /// کد رهگیری			
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;")]
        public string TrackingCode { get; set; }        
    }
}
