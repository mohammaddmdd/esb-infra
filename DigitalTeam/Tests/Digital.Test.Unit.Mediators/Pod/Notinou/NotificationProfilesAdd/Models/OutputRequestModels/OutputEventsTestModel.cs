using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models.OutputRequestModels
{
    public class OutputEventsTest
    {
        /// <summary>
        /// فعال یا غیرفعال بودن رویداد
        /// </summary>
        [JsonProperty("businessActivation", NullValueHandling = NullValueHandling.Ignore)]
        public bool? BusinessActivation { get; set; }

        [JsonProperty("eventId", NullValueHandling = NullValueHandling.Ignore)]
        public long EventId { get; set; }

        /// <summary>
        /// اطلاعات مورد نیاز برای شخصی سازی رویداد
        /// </summary>
        [JsonProperty("conditions", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputConditionsTest> Conditions { get; set; }

        /// <summary>
        /// لیستی از اطلاعات تماسی کاربر
        /// </summary>
        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputContactInfoTest> ContactInfo { get; set; }

    }
}
