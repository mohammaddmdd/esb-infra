using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.NotificationProfilesAdd.Models.InputRequestModels
{
    public class InputExtraInfoTest
    {
        /// <summary>
        /// لیستی از اطلاعات تماسی کاربر
        /// </summary>
        public List<InputContactInfoTest> ContactInfo { get; set; }

        /// <summary>
        /// اطلاعات تماسی برای دسته بندی رویداد ها
        /// </summary>
        public List<InputEventCategoriesTest> EventCategories { get; set; }

        /// <summary>
        /// اطلاعات رویداد ها برای شخصی سازی
        /// </summary>
        public List<InputEventsTest> Events { get; set; }

        /// <summary>
        /// شناسه ثانویه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string SecondaryIdType { get; set; }
    }
}
