using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.In.Core.SearchChequeIssuanceBillNumber.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نوع چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Certified { get; set; }

        /// <summary>
        /// شماره چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ChequeNumber { get; set; }

        /// <summary>
        /// کد بانک صادرکننده چک
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestedBankCode { get; set; }
    }
}