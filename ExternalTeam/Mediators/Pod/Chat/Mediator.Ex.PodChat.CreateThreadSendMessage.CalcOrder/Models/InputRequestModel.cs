using System.Linq;
using Newtonsoft.Json;
using System.ComponentModel;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using Mediator.Ex.PodChat.CreateThreadSendMessage.CalcOrder.Shares;

namespace Mediator.Ex.PodChat.CreateThreadSendMessage.CalcOrder.Models
{
    public class InputRequest
    {
        [Description("متن پیام ارسالی")]
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string MessageBody { get; set; }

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
                errorList.Add(new ErrorItemWithValue
                {
                    Code = (int)RsCodeType.EmptyField,
                    ParamName = nameof(Identities),
                    ParamPath = nameof(Identities),
                    Values = null
                });

            if (errorList.Any())
                throw new MediatorException("Invalid Request",(int)RsCodeType.WrongInputParameters, errorList);
        }
    }
}
