using Mediator.Dgt.PodNotinou.InvokeEvent.Helpers;
using ServiceBus.ApiGateway.Core.Business.Exceptions;
using System.Collections.Generic;
using System.ComponentModel;

namespace Mediator.Dgt.PodNotinou.InvokeEvent.Models.InputRequestModels
{
    public class InputRecipientInfos
    {
        /// <summary>
        /// اطلاعات اکشن از نوع ایمیل در سطح دریافت ‌کننده
        /// </summary>
        public InputEmailInfo EmailInfo { get; set; }

        public string FinalMobileNumber { get; set; }

        /// <summary>
        /// شناسه اصلی کاربر مقصد
        /// </summary>
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع شناسه اصلی
        /// </summary>
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// اطلاعات اکشن از نوع پوش در سطح دریافت‌کننده
        /// </summary>
        public InputRecepientPushInfo PushInfo { get; set; }

        /// <summary>
        /// شناسه ثانویه کابر مقصد
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه
        /// </summary>
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// یک مپ از دوتایی‌های نام متغیر و مقدار آن
        /// </summary>
        public Dictionary<string, string> Variables { get; set; }

        //public void Validate(List<ErrorItem> errorList, string path)
        //{
        //    Variables?.ValidateDictionary(errorList, false, $"{path}.Variables", "Variables");
        //    PushInfo?.Validate(errorList, $"{path}.PushInfo");
        //}
    }
}