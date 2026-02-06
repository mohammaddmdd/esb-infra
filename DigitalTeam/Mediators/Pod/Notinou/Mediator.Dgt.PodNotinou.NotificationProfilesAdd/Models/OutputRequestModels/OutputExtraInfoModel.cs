using Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.InputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.OutputRequestModels
{
    public class OutputExtraInfo
    {
        /// <summary>
        /// لیستی از اطلاعات تماسی کاربر
        /// </summary>
        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputContactInfo> ContactInfo { get; set; }

        /// <summary>
        /// اطلاعات تماسی برای دسته بندی رویداد ها
        /// </summary>
        [JsonProperty("eventCategories", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEventCategories> EventCategories { get; set; }

        /// <summary>
        /// اطلاعات رویداد ها برای شخصی سازی
        /// </summary>
        [JsonProperty("events", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputEvents> Events { get; set; }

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

        [JsonProperty("withPrimaryContactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public bool? WithPrimaryContactInfo { get; set; }

        /// <summary>
        ///لیست نقش های کاربری  
        /// </summary>
        [JsonProperty("roles", NullValueHandling = NullValueHandling.Ignore)]
        public List<string> Roles { get; set; }

        public static OutputExtraInfo Create(InputExtraInfo data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputExtraInfo
            {
                SecondaryId = data.SecondaryId,
                SecondaryIdType = data.SecondaryIdType,
                ContactInfo = data.ContactInfo?.Select(OutputContactInfo.Create).ToList(),
                EventCategories = data.EventCategories?.Select(OutputEventCategories.Create).ToList(),
                Events = data.Events?.Select(x => OutputEvents.Create(x, logger)).ToList(),
                WithPrimaryContactInfo = data.WithPrimaryContactInfo,
                Roles = data.Roles
            };
        }
    }
}
