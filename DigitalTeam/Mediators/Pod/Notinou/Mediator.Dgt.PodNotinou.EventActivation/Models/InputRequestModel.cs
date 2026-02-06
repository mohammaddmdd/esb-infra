using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Dgt.PodNotinou.EventActivation.Models
{
    public class InputRequest
    {
        [Description("فعال یا غیر فعال بودن رویداد")]
        [JsonProperty(Required = Required.Always)]
        public bool Active { get; set; }

        [Description("شناسه رویداد")]
        [JsonProperty(Required = Required.Always)]
        public long EventId { get; set; }

        [Description("شناسه اصلی کاربر")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        [Description("نوع شناسه اصلی کاربر")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        [Description("شناسه ثانویه کاربر")]
        public string SecondaryId { get; set; }

        [Description("نوع شناسه ثانویه کاربر")]
        public string SecondaryIdType { get; set; }

        public bool? Owner { get; set; }
    }
}
