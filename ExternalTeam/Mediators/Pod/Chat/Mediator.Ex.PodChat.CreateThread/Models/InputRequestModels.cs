using Mediator.Ex.PodChat.CreateThread.Helpers;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.ComponentModel;

namespace Mediator.Ex.PodChat.CreateThread.Models
{
    public class InputRequest
    {      
        [Description("لیست شناسه ها")]
        [JsonProperty(Required = Required.Always)]
        public List<string> Identities { get; set; }

        [Description("نوع شناسه ها")]
        [JsonProperty(Required = Required.Always)]
        public int IdentityType { get; set; }

        [Description("توکن ارسال کننده")]        
        public string BotId { get; set; }

        [Description("فضای انحصاری اپ ها")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ContactType { get; set; }

        [Description("نام بات ارسال کننده")]
        public string BotName { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (Identities==null || !Identities.Any())
                errorList.Add(CommonHelper.GetErrorItem(1313, "UserIdentities", Identities));    
            
            if(string.IsNullOrEmpty(BotId) &&  string.IsNullOrEmpty(BotName))
                errorList.Add(CommonHelper.GetErrorItem(3064, "BotId", BotId));

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }
    }
}
