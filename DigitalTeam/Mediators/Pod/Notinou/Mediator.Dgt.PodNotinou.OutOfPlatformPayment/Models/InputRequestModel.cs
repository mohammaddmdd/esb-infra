using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.PodNotinou.OutOfPlatformPayment.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شماره فاکتور
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string InvoiceId { get; set; }

        /// <summary>
        /// صاحب کسب و کار	
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }
    }
}
