using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.SamaCheque.DoClear.Models
{
    public class InputRequest
    {
        [Description("اطلاعات رفع سوء چك")]
        [JsonProperty(Required = Required.Always)]
        public DoClear DoClear { get; set; }

        [Description("كد رهگيري درخواست")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string RequestInfo { get; set; }
    }
}
