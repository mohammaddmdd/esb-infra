using Mediator.Ex.PodChat.CreateThread.SmsByQueue.Result.Models.SubModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Ex.PodChat.CreateThread.SmsByQueue.Result.Models
{
    public class InputRequest
    {
        [Description("لیست شناسه ها")]
        [JsonProperty(Required = Required.Always)]
        public List<string> Identities { get; set; }

        [Description("متن پیام")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MessageBody { get; set; }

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
    }

    public class InputRequestInternalThread
    {
        public bool IsSuccess { get; set; }

        public InternalResultDataThread ResultData { get; set; }
    }

    public class InputRequestInternalGetKey
    {
        public string KeyId { get; set; }

        public string PublicKey { get; set; }
    }
}
