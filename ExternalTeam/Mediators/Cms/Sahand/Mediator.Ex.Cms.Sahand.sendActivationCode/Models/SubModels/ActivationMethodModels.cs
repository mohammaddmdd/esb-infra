using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Cms.Sahand.SendActivationCode.Models.SubModels
{
    public class ActivationMethodInputRequest
    {
        [Description("روش ارسال کدفعالسازی")]
        [JsonProperty("type", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:64)=>1114")]
        public string Type { get; set; }


        [Description("مقدار(شماره موبایل)")]
        [JsonProperty("value", Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:64)=>1114")]
        public string Value { get; set; }
    }
}
