using Newtonsoft.Json;

namespace Digital.Test.Unit.Mediators.Pod.Notinou.BatchProfileEventsActivation.Models.InputRequestModels
{
    public class InputProfileEventTest
    {
        /// <summary>
        /// شناسه اصلی پروفایل کاربر
        /// </summary>
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع شناسه اصلی پروفایل کاربر
        /// </summary>
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// شناسه ثانویه پروفایل
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه پروفایل
        /// </summary>
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// شناسه رویداد
        /// </summary>
        public long? EventId { get; set; }

        /// <summary>
        /// نام دسته بندی رویداد
        /// </summary>
        public string EventCategory { get; set; }

        /// <summary>
        /// فعال یا غیر فعال نمودن رویداد(ها) برای پروفایل
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Active { get; set; }
    }
}