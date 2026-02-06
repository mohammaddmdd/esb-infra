using Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models.InputRequestModels;
using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models.OutputRequestModels
{
    public class OutputProfileEventTest
    {
        /// <summary>
        /// شناسه اصلی پروفایل کاربر
        /// </summary>
        [JsonProperty("primaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع شناسه اصلی پروفایل کاربر
        /// </summary>
        [JsonProperty("primaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// شناسه ثانویه پروفایل
        /// </summary>
        [JsonProperty("secondaryId", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه پروفایل
        /// </summary>
        [JsonProperty("secondaryIdType", NullValueHandling = NullValueHandling.Ignore)]
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// شناسه رویداد
        /// </summary>
        [JsonProperty("eventId", NullValueHandling = NullValueHandling.Ignore)]
        public long? EventId { get; set; }

        /// <summary>
        /// نام دسته بندی رویداد
        /// </summary>
        [JsonProperty("eventCategory", NullValueHandling = NullValueHandling.Ignore)]
        public string EventCategory { get; set; }

        /// <summary>
        /// فعال یا غیر فعال نمودن رویداد(ها) برای پروفایل
        /// </summary>
        [JsonProperty("active", NullValueHandling = NullValueHandling.Ignore)]
        public bool Active { get; set; }

        public static OutputProfileEventTest Create(InputProfileEventTest data)
        {
            if (data == null)
                return null;

            return new OutputProfileEventTest()
            {
                SecondaryId = data.SecondaryId,
                PrimaryIdType = data.PrimaryIdType,
                PrimaryId = data.PrimaryId,
                EventId = data.EventId,
                EventCategory = data.EventCategory,
                Active = data.Active,
                SecondaryIdType = data.SecondaryIdType
            };
        }
    }
}