using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Digital.Test.Unit.Mediators.Pod.Podium.GenerateQRCode.Models
{
    public class InputRequestTest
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