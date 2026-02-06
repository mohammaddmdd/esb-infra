using Mediator.Ex.PodChat.CreateThread.Mock.Helpers;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.PodChat.CreateThread.Mock.Models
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
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string BotId { get; set; }

        [Description("فضای انحصاری اپ ها")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string ContactType { get; set; }

        internal void Validate()
        {
            var errorList = new List<ErrorItemWithValue>();

            if (!Identities.Any())
                errorList.Add(CommonHelper.GetErrorItem(1313, "UserIdentities", Identities));           

            if (errorList.Any())
                throw new MediatorException("InvalidRequest", 1038, errorList);
        }
    }
}
