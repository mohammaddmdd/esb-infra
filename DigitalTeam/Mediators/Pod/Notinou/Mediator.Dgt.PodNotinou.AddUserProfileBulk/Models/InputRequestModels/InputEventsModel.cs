using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels
{
    public class InputEvents
    {
        /// <summary>
        /// فعال یا غیرفعال بودن رویداد
        /// </summary>
        public bool? BusinessActivation { get; set; }

        /// <summary>
        /// اطلاعات مورد نیاز برای شخصی سازی رویداد
        /// </summary>
        public List<InputConditions> Conditions { get; set; }

        /// <summary>
        /// لیستی از اطلاعات تماسی کاربر
        /// </summary>
        public List<InputContactInfo> ContactInfo { get; set; }

        /// <summary>
        /// شناسه رویداد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long EventId { get; set; }
    }
}
