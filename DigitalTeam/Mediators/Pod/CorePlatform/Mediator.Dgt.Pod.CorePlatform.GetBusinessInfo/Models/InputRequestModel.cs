using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.GetBusinessInfo.Models
{
    public class InputRequest
    {
        /// <summary>
        /// توکن کسب و کاری
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PodToken { get; set; }
    }
}
