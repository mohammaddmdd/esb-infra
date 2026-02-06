using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Medad.DocumentPreview.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه منحصر به فرد سند
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Slug { get; set; }

       
    }
}
