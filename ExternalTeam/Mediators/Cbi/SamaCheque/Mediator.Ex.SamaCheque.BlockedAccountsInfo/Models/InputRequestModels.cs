using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.BlockedAccountsInfo.Models
{
    public class InputRequest
    {
        [Description("كد رهگيري چك")]
        [JsonProperty(Required = Required.Always)]
        public long IdCheque { get; set; }

        [Description("كد رهگيري درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestInfo { get; set; }
    }
}
