using Mediator.Dgt.PodNotinou.InvokeEvent.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Dgt.PodNotinou.InvokeEvent.Models
{
    public class InputRequest
    {
        [Description("نام رویداد")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string EventName { get; set; }


        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FireId { get; set; }

        [Description("لیست اطلاعات مربوط به دریافت‌کنندگان")]
        [JsonProperty(Required = Required.Always)]
        public List<InputRecipientInfos> RecipientInfos { get; set; }

        [Description("یک مپ از دوتایی‌های نام متغیر و مقدار آن")]
        public Dictionary<string, string> Variables { get; set; }

        [Description("ایمیل")]
        public InputEmailInfo EmailInfo { get; set; }

        [Description("اطلاعات اکشن از نوع پوش در سطح دریافت‌ کننده")]
        public InputPushInfo PushInfo { get; set; }

        [Description("لیست نقش های کاربری")]
        public List<string> Roles { get; set; }

        [Description("شناسه کاربری")]
        public long? UserId { get; set; }

        [Description("نام کاربری")]
        public string Username { get; set; }

        [Description("تگ جهت شناسایی درخواست")]
        public string Label { get; set; }

        [Description("توکن احراز هویت")]
        public string Token { get; set; }
    }
}