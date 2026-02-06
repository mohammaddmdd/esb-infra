using Mediator.Ex.Pod.EventsFire.Helpers;
using Mediator.Ex.Pod.EventsFire.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;

namespace Mediator.Ex.Pod.EventsFire.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نام رویداد
        /// </summary>        
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string EventName { get; set; }

        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string FireId { get; set; }

        /// <summary>
        /// لیست اطلاعات مربوط به دریافت‌کنندگان
        /// </summary>
        [JsonProperty(Required = Required.Always)]        
        public List<InputRecipientInfos> RecipientInfos { get; set; }
        /// <summary>
        /// یک مپ از دوتایی‌های نام متغیر و مقدار آن
        /// </summary>
        public Dictionary<string, string> Variables { get; set; }

        /// <summary>
        /// ایمیل
        /// </summary>
        public InputEmailInfo EmailInfo { get; set; }

        /// <summary>
        /// اطلاعات اکشن از نوع پوش در سطح دریافت‌ کننده
        /// </summary>
        public InputPushInfo PushInfo { get; set; }

        public void Validate()
        {
            var errorList = new List<ErrorItem>();

            //Variables?.ValidateDictionary(errorList, false, $"Variables");

            if (RecipientInfos == null || !RecipientInfos.Any())
                errorList.Add(ExceptionHelper.GenerateError(3064, "RecipientInfos"));
            //else
            //    for (int i = 0; i < RecipientInfos.Count; i++)
            //        RecipientInfos[i].Validate(errorList, $"RecipientInfos[{i}]");

            //PushInfo?.Validate(errorList, $"PushInfo");

            if (errorList.Any())
                throw new MediatorException("BadInput", 1038, errorList);
        }
    }
}
