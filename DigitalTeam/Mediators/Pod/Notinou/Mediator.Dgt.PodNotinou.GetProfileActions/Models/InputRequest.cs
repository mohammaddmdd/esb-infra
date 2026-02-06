using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Dgt.PodNotinou.GetProfileActions.Models
{
    public class InputRequest
    {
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

        [Description("کاربر درخواست دهنده سرویس، صاحب اصلی پروفایل ها است یا به عنوان مشتری بیزیس دیگری قصد آن عملیات را دارد")]
        public bool? Owner { get; set; }

        [Description("شناسه ثانویه کاربر")]
        public string SecondaryId { get; set; }

        [Description("نوع شناسه ثانویه کاربر")]
        public string SecondaryIdType { get; set; }
    }
}
