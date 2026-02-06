using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.SSO.EditCalendar.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه تقویم
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long CalendarId { get; set; }

        /// <summary>
        /// نام تقویم
        /// </summary>
        public string CalendarName { get; set; }

        /// <summary>
        /// توضیحات تقویم
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// عرض جغرافیایی
        /// </summary>
        public string Latitude { get; set; }

        /// <summary>
        /// طول جغرافیایی
        /// </summary>
        public string Longitude { get; set; }

        /// <summary>
        /// منطقه زمانی در تقویم
        /// </summary>
        public string TimeZone { get; set; }

        /// <summary>
        /// سطح دسترسی کاربر روی تقویم
        /// </summary>
        public string AccessLevel { get; set; }

        /// <summary>
        /// کد رنگ
        /// </summary>
        public string Color { get; set; }

        /// <summary>
        /// لیستی از شناسه برچسب ها	
        /// </summary>
        public List<long> Tags { get; set; }
    }
}
