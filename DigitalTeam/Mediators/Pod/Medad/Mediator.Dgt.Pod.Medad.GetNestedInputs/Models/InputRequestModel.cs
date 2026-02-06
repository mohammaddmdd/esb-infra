using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Medad.GetNestedInputs.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه منحصر به فرد سند
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Slug { get; set; }
    }
}
