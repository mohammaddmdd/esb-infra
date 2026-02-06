using Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.InputRequestModels;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.PodNotinou.NotificationProfilesAdd.Models.OutputRequestModels
{
    public class OutputEvents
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
        public List<OutputConditions> Conditions { get; set; }

        /// <summary>
        /// لیستی از اطلاعات تماسی کاربر
        /// </summary>
        [JsonProperty("contactInfo", NullValueHandling = NullValueHandling.Ignore)]
        public List<OutputContactInfo> ContactInfo { get; set; }

        public static OutputEvents Create(InputEvents data, ILogger logger)
        {
            if (data == null)
                return null;

            return new OutputEvents
            {
                BusinessActivation = data.BusinessActivation,
                EventId = data.EventId,
                Conditions = data.Conditions?.Select(x => OutputConditions.Create(x, logger)).ToList(),
                ContactInfo = data.ContactInfo?.Select(OutputContactInfo.Create).ToList(),
            };
        }
    }
}
