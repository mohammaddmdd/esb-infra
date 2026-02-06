using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.PodChat.SendMessage.Models
{
    public class InputRequest
    {
        [Description("متن پیام")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MessageBody { get; set; }

        [Description("شناسه ترد")]
        [JsonProperty(Required = Required.Always)]
        public ulong SubjectId { get; set; }

        [Description("کلید عمومی رمزنگاری")]
        public string PublicKey { get; set; }

        [Description("شناسه رمزنگاری پاد")]
        public string KeyId { get; set; }

        [Description("توکن ارسال کننده")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BotId { get; set; }

        [Description("فضای انحصاری اپ ها")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ContactType { get; set; }

        [Description("متن پیامک")]
        public string SmsBody { get; set; }

        public string ForwardedUniqueIds { get; set; }
        public string ForwardedMessageIds { get; set; }
    }

    public class SendSmsByChat
    {
        [JsonProperty("mobiles")]
        public List<string> Mobiles { get; set; }

        [JsonProperty("smsTypeId")]
        public long SmsTypeId { get; set; }

        [JsonProperty("serviceName")]
        public string ServiceName { get; set; }

        [JsonProperty("tracker")]
        public string Tracker { get; set; }

        [JsonProperty("messageBody")]
        public string MessageBody { get; set; }

        [JsonProperty("ssoId", NullValueHandling = NullValueHandling.Ignore)]
        public long? SsoId { get; set; }
    }

    public class SendSmsByChatFirstWrapper
    {
        [JsonProperty("smsRequest")]
        public SendSmsByChat SmsRequest { get; set; }
    }
}