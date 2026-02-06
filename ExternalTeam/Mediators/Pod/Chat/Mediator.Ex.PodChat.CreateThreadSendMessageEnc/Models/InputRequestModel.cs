using Mediator.Ex.PodChat.CreateThreadSendMessageEnc.Helpers;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.PodChat.CreateThreadSendMessageEnc.Models
{
    public class InputRequest
    {
        [Description("متن پیام")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MessageBody { get; set; }

        [Description("لیست شناسه ها")]
        [JsonProperty(Required = Required.Always)]
        public List<string> Identities { get; set; }

        [Description("نوع شناسه ها")]
        [JsonProperty(Required = Required.Always)]        
        public int IdentityType { get; set; }        

        [Description("کلید عمومی رمزنگاری")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PublicKey { get; set; }

        [Description("شناسه رمزنگاری پاد")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string KeyId { get; set; }

        [Description("تایپ ارسال کننده پیام")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]        
        public string PodChatBotType { get; set; }

        internal void Validate(Dictionary<string,string> botMappings, bool checkBotType)
        {
            var errorList = new List<ErrorItemWithValue>();

            if (!Identities.Any())
                errorList.Add(CommonHelper.GetErrorItem(1313, "UserIdentities", Identities));

            if(checkBotType && !botMappings.ContainsKey(PodChatBotType.ToLower()))
                errorList.Add(CommonHelper.GetErrorItem(1194, "PodChatBotType", PodChatBotType));

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }       
    }
}
