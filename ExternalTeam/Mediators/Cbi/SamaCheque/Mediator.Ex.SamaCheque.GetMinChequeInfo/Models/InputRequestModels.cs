using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.GetMinChequeInfo.Models
{
    public class InputRequest
    {
        /// <summary>
        /// كد رهگيری چك
        /// </summary>

        [JsonProperty(Required = Required.Always)]
        public long IdCheque { get; set; }

        /// <summary>
        /// كد رهگيری درخواست
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestInfo { get; set; }
    }
}
