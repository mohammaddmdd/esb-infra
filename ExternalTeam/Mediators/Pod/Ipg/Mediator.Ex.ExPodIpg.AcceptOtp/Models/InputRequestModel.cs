using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.PodIpg.AcceptOtp.Models
{
    public class InputRequest
    {
        [Description("خروجی سرویس هندشیک")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string KeyId { get; set; }

        [Description("شماره همراه")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CellphoneNumber { get; set; }

        [Description("کدارسال شده به مشتری")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Otp { get; set; }
    }
}
