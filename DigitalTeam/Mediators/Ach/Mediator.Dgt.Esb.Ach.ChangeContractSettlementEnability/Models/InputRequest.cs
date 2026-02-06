using ServiceBus.ApiGateway.Core.Business.Helper;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Esb.Ach.ChangeContractSettlementEnability.Models
{
    public class InputRequest
    {
        /// <summary>
        /// شماره شبا
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:50)=>1417")]
        public string Iban { get; set; }

        // <summary>
        /// وضعیت
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Enable { get; set; }
    }
}