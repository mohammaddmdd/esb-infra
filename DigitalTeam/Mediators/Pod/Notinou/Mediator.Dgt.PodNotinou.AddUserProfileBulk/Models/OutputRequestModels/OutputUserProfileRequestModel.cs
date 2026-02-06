using Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.InputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.AddUserProfileBulk.Models.OutputRequestModels
{
    public class OutputUserProfileRequest
    {
        /// <summary>
        /// اطلاعات تماسی پروفایل اصلی
        /// </summary>
        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public OutputContactInfo ContactInfo { get; set; }

        /// <summary>
        /// لیستی از دسته بندی های رویدادها
        /// </summary>
        [JsonProperty("eventCategories", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEventCategories> EventCategories { get; set; }

        /// <summary>
        /// اطلاعات رویدادها برای شخصی سازی یک رویداد
        /// </summary>
        [JsonProperty("events", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEvents> Events { get; set; }

        /// <summary>
        /// یستی از اطلاعات مربوط به پروفایلهای ثانویه کاربر
        /// </summary>
        [JsonProperty("extraInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputExtraInfo> ExtraInfo { get; set; }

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
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه sso کاربر پاد
        /// </summary>
        [JsonProperty("ssoId", NullValueHandling = NullValueHandling.Ignore)]
        public long? SsoId { get; set; }

        /// <summary>
        /// نقش های کاربری بصورت لیست رشته ای
        /// </summary>
        [JsonProperty("roles", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Roles { get; set; }

        public static OutputUserProfileRequest Create(InputUserProfileRequest data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputUserProfileRequest()
            {
                PrimaryId = data.PrimaryId,
                PrimaryIdType = data.PrimaryIdType,
                Owner = data.Owner,
                Events = data.Events?.Select(x => OutputEvents.Create(x, logger)).ToList(),
                ExtraInfo = data.ExtraInfo?.Select(x => OutputExtraInfo.Create(x, logger)).ToList(),
                ContactInfo = OutputContactInfo.Create(data.ContactInfo),
                EventCategories = data.EventCategories?.Select(OutputEventCategories.Create).ToList(),
                SsoId = data.SsoId,
                Roles = data.Roles
            };
        }
    }
}

