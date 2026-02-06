using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models.InputRequestModels
{
    public class InputEventsTest
    {
        /// <summary>
        /// فعال یا غیرفعال بودن رویداد
        /// </summary>
        public bool? BusinessActivation { get; set; }

        [JsonProperty(Required = Required.Always)]
        public long EventId { get; set; }

        /// <summary>
        /// اطلاعات مورد نیاز برای شخصی سازی رویداد
        /// </summary>
        public List<InputConditionsTest> Conditions { get; set; }

        /// <summary>
        /// لیستی از اطلاعات تماسی کاربر
        /// </summary>
        public List<InputContactInfoTest> ContactInfo { get; set; }
    }
}
