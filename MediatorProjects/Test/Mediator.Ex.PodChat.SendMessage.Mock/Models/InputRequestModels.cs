using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.PodChat.SendMessage.Mock.Models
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

        public string ForwardedUniqueIds { get; set; }
        public string ForwardedMessageIds { get; set; }
    }
}