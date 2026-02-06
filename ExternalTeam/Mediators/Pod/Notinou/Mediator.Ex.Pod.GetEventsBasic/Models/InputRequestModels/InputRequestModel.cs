using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.Pod.GetEventsBasic
{
    public class InputRequest
    {
        [Description("کاربر درخواست دهنده سرویس، صاحب اصلی پروفایل ها است یا به عنوان مشتری بیزیس دیگری قصد آن عملیات را دارد")]
        public bool? Owner { get; set; }

        [Description("شناسه اصلی کاربر")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        [Description("نوع شناسه اصلی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        [Description("شناسه ثانویه کاربر")]
        public string SecondaryId { get; set; }

        [Description("نوع شناسه ثانویه")]
        public string SecondaryIdType { get; set; }

        [Description("شماره اولین آیتم")]
        public long? Offset { get; set; }

        [Description("اندازه لیست خروجی")]
        public long? Size { get; set; }

        public void SetDefaultPageSize(long defaultSize)
        {
            Size = Size==null ? defaultSize : Size;
        }
    }
}
