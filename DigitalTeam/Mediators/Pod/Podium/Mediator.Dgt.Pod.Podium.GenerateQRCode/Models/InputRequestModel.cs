using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.Podium.GenerateQRCode.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه فاکتور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InvoiceId { get; set; }

        /// <summary>
        /// استعلام فاکتور
        /// </summary>
        public bool? ExtraContent { get; set; }
    }
}