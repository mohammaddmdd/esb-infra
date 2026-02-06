using Mediator.Dgt.PodNotinou.InvokeEvent.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Dgt.PodNotinou.InvokeEvent.Models.InputRequestModels
{
    public class BaseInputPushInfo
    {

        ///// <summary>
        ///// کانفیگ پوش برای پلتفرم اندوریدس
        ///// </summary>
        //public InputAndroidConfig AndroidConfig { get; set; }

        /// <summary>
        /// شناسه اپلیکیشن
        /// </summary>
        public string AppId { get; set; }

        /// <summary>
        /// دیتای مورد نیاز جهت ارسال به sdk های کلاینت
        /// </summary>
        public Dictionary<string, string> Data { get; set; }

        /// <summary>
        /// url  یا ادرس عکس ارسالی به sdk  کلاینت همه پلتفرم ها
        /// </summary>
        public string Image { get; set; }

        /// <summary>
        /// نوع پلتفرم(هایی) که قسمت ارسال پوش به انها را دارید
        /// </summary>
        public List<string> Platforms { get; set; }

        /// <summary>
        /// عنوان پوش ارسالی
        /// </summary>
        public string Title { get; set; }

        //public void Validate(List<ErrorItem> errorList, string path)
        //{
        //    Data?.ValidateDictionary(errorList, false, $"{path}.Data", "Data");
        //}
    }
}