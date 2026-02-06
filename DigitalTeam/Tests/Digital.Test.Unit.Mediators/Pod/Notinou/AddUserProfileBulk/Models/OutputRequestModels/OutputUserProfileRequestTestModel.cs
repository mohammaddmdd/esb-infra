using Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.InputRequestModels;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputUserProfileRequestTest
    {
        /// <summary>
        /// اطلاعات تماسی پروفایل اصلی
        /// </summary>
        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public OutputContactInfoTest ContactInfo { get; set; }

        /// <summary>
        /// لیستی از دسته بندی های رویدادها
        /// </summary>
        [JsonProperty("eventCategories", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEventCategoriesTest> EventCategories { get; set; }

        /// <summary>
        /// اطلاعات رویدادها برای شخصی سازی یک رویداد
        /// </summary>
        [JsonProperty("events", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEventsTest> Events { get; set; }

        /// <summary>
        /// یستی از اطلاعات مربوط به پروفایلهای ثانویه کاربر
        /// </summary>
        [JsonProperty("extraInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputExtraInfoTest> ExtraInfo { get; set; }

        /// <summary>
        ///شناسه اصلی کاربر
        /// </summary>
        [JsonProperty("primaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string PrimaryId { get; set; }

        /// <summary>
        ///نوع شناسه اصلی کاربر
        /// </summary>
        [JsonProperty("primaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// درصورتیکه که کاربر صاحب کسب و کار است مقدار این فیلد true می باشد
        /// </summary>
        [JsonProperty("owner", NullValueHandling = NullValueHandling.Ignore)]
        public bool? Owner { get; set; }

        /// <summary>
        /// شناسه sso کاربر پاد
        /// </summary>
        [JsonProperty("ssoId", NullValueHandling = NullValueHandling.Ignore)]
        public long? SsoId { get; set; }

        public static OutputUserProfileRequestTest Create(InputUserProfileRequestTest data)
        {
            if (data == null)
                return null;

            return new OutputUserProfileRequestTest()
            {
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                Owner = data.Owner,
                Events = data.Events?.Select(OutputEventsTest.Create).ToList(),
                ExtraInfo = data.ExtraInfo?.Select(OutputExtraInfoTest.Create).ToList(),
                ContactInfo = OutputContactInfoTest.Create(data.ContactInfo),
                EventCategories = data.EventCategories?.Select(OutputEventCategoriesTest.Create).ToList(),
                SsoId = data.SsoId
            };
        }
    }
}

