using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SaftehV3Hovita.GuaranteeFinalize.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شناسه درخواست
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestId { get; set; }

        /// <summary>
        /// رشته PDF امضا شده سفته توسط كارگرار و ذينفعان
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SignedPdf { get; set; }

        /// <summary>
        /// شناسه کلاینت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ClientInfo { get; set; }
    }
}
