using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;
using Newtonsoft.Json;

namespace Mediator.Proxy.SabteAhval.GetPersonImage.Models
{
    public class InputRequest
    {

        [Description("سریال")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CardSerial { get; set; }

        [Description("شماره ملی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyNumericString=>3064;Length(10:10)=>1114")]
        public string NationalId { get; set; }
    }

}
