using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.InquiryEventActions.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه رویداد
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long EventId { get; set; }

        /// <summary>
        /// آیا صاحب کسب و کار هستید یا خیر؟
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// تعداد ایتم بازگشتی
        /// </summary>
        public int? Size { get; set; }

        /// <summary>
        /// پارامتر صفحه بندی
        /// </summary>
        public int? Offset { get; set; }

        /// <summary>
        /// نمایش اکشن های شخصی سازی نشده کسب و کار اصلی
        /// </summary>
        public bool? ShowAllActions { get; set; }
    }
}
