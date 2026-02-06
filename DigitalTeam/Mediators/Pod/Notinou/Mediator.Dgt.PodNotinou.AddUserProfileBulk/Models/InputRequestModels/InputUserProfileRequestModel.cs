using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels
{
    public class InputUserProfileRequest
    {
        /// <summary>
        /// اطلاعات تماسی پروفایل اصلی
        /// </summary>
        public InputContactInfo ContactInfo { get; set; }

        /// <summary>
        /// لیستی از دسته بندی های رویدادها
        /// </summary>
        public List<InputEventCategories> EventCategories { get; set; }

        /// <summary>
        /// اطلاعات رویدادها برای شخصی سازی
        /// </summary>
        public List<InputEvents> Events { get; set; }

        /// <summary>
        /// یستی از اطلاعات مربوط به پروفایلهای ثانویه کاربر
        /// </summary>
        public List<InputExtraInfo> ExtraInfo { get; set; }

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
        /// صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه sso کاربر پاد
        /// </summary>
        public long? SsoId { get; set; }

        /// <summary>
        /// لیست نقش های کاربری
        /// </summary>
        public List<string> Roles { get; set; }
    }
}
