using Newtonsoft.Json;
using System.ComponentModel;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Ex.Sahand.TokenChangeStatus.Models
{
    public class InputRequest
    {
        [Description("کد پیگیری ارسالی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:8)=>1114")]
        public string Trace { get; set; }

        [Description("شناسه دنا")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(11:11)=>1114")]
        public string TokenRequestorId { get; set; }

        [Description("شناسه نشانه در سامانه سهند")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064;Length(:50)=>1114")]
        public string TokenUniqueReference { get; set; }       

        [Description("وضعیت")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Length(:2)=>1194")]
        public int Status { get; set; }
    }
}
