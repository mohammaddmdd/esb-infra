using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
namespace Mediator.Dgt.Pod.Podium.SetOrder.Models.InputRequestModels
{
    public class InputDimension
    {
        /// <summary>
        ///عرض بسته	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Width { get; set; }

        /// <summary>
        ///طول بسته	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Height { get; set; }

        /// <summary>
        ///ارتفاع بسته	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Depth { get; set; }

    }
}
