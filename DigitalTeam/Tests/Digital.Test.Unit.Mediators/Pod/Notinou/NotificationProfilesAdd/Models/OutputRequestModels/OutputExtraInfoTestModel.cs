using Newtonsoft.Json;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models.OutputRequestModels
{
    public class OutputExtraInfoTest
    {
        /// <summary>
        /// لیستی از اطلاعات تماسی کاربر
        /// </summary>
        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputContactInfoTest> ContactInfo { get; set; }

        /// <summary>
        /// اطلاعات تماسی برای دسته بندی رویداد ها
        /// </summary>
        [JsonProperty("eventCategories", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEventCategoriesTest> EventCategories { get; set; }

        /// <summary>
        /// اطلاعات رویداد ها برای شخصی سازی
        /// </summary>
        [JsonProperty("events", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEventsTest> Events { get; set; }

        /// <summary>
        /// شناسه ثانویه
        /// </summary>
        [JsonProperty("secondaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه
        /// </summary>
        [JsonProperty("secondaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryIdType { get; set; }
    }
}
