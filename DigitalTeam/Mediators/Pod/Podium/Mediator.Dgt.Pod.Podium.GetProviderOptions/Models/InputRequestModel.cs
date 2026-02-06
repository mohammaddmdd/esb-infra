using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Podium.GetProviderOptions.Models
{
    public class InputRequest
    {
        /// <summary>
        ///شماره سفارش
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string OrderId { get; set; }
    }
}
