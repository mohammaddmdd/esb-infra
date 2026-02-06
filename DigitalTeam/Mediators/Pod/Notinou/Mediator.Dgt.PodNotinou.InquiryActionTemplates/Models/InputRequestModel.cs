using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.InquiryActionTemplates.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه اکشن
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long ActionId { get; set; }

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
    }

}
