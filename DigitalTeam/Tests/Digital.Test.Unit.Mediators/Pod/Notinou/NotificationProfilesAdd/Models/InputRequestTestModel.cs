using Newtonsoft.Json;
using Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models.InputRequestModels;
using System.Collections.Generic;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// اطلاعات تماسی پروفایل اصلی
        /// </summary>
        public InputContactInfoTest ContactInfo { get; set; }

        /// <summary>
        /// لیستی از دسته بندی های رویدادها
        /// </summary>
        public List<InputEventCategoriesTest> EventCategories { get; set; }

        /// <summary>
        /// اطلاعات رویدادها برای شخصی سازی
        /// </summary>
        public List<InputEventsTest> Events { get; set; }

        /// <summary>
        /// یستی از اطلاعات مربوط به پروفایلهای ثانویه کاربر
        /// </summary>
        public List<InputExtraInfoTest> ExtraInfo { get; set; }

        /// <summary>
        ///شناسه اصلی کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryId { get; set; }

        /// <summary>
        ///نوع شناسه اصلی کاربر
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// درصورتیکه که کاربر صاحب کسب و کار است مقدار این فیلد true می باشد
        /// </summary>
        public bool? Owner { get; set; }
    }
}
