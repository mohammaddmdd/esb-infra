using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.In.Pod.SentToChat.Request.Models
{
    public class ChatRequestModel
    {
        [JsonProperty(Required = Required.Always)]
        public string MessageBody { get; set; }

        [JsonProperty(Required = Required.Always)]
        //با توجه به IdentityType مقداردهی می شود 
        public List<string> Identities { get; set; }

        [JsonProperty(Required = Required.Always)]
        //SSO_ID =1,CONTACT_ID=2,CELLPHONE_NUMBER=3,USERNAME=4,ID=5,CORE_USER_ID=6      
        public int IdentityType { get; set; }

        [JsonProperty(Required = Required.Always)]
        //مقدار از سرویس دریافت کلید پاد
        public string PublicKey { get; set; }

        [JsonProperty(Required = Required.Always)]
        //مقدار از سرویس دریافت کلید پاد
        public string KeyId { get; set; }

        [JsonProperty(Required = Required.Always)]
        public string PodChatBotType { get; set; }
    }
}
