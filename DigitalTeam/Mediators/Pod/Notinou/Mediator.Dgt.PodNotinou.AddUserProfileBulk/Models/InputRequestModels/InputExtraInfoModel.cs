using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels
{
    public class InputExtraInfo
    {
        /// <summary>
        /// لیستی از اطلاعات تماسی کاربر
        /// </summary>
        public List<InputContactInfo> ContactInfo { get; set; }

        /// <summary>
        /// اطلاعات تماسی برای دسته بندی رویداد ها
        /// </summary>
        public List<InputEventCategories> EventCategories { get; set; }

        /// <summary>
        /// اطلاعات رویداد ها برای شخصی سازی
        /// </summary>
        public List<InputEvents> Events { get; set; }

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

        /// <summary>
        /// ارسال پیام به اطلاعات ارتباطی لایه پروفایل اولیه
        /// </summary>
        public bool? WithPrimaryContactInfo { get; set; }

        /// <summary>
        /// لیست نقش های کاربری
        /// </summary>
        public List<string> Roles { get; set; }
    }
}
