using Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.InputRequestModels;
using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using System.Collections.Generic;

namespace Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models
{
    public class InputRequest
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
        /// درصورتیکه که کاربر صاحب کسب و کار است مقدار این فیلد true می باشد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه کاربری
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// نام کاربری
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        ///لیست نقش های کاربری  
        /// </summary>
        public List<string> Roles { get; set; }
        
    }
}
