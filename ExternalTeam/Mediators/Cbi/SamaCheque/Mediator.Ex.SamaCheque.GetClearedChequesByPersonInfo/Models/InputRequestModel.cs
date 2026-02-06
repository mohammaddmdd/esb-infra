using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.GetClearedChequesByPersonInfo.Models
{
    public class InputRequest
    {
        [Description("اطلاعات شخص")]
        [JsonProperty(Required = Required.Always)]
        public PersonInfo PersonInfo { get; set; }

        [Description("كد رهگيري درخواست")]
        [JsonProperty("RequestInfo", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestInfo { get; set; }
    }
}
