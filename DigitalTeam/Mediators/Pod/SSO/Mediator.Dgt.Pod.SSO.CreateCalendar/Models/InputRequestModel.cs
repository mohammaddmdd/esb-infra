using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;
using ServiceBus.ApiGateway.Core.Business.Mediator;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Mediator.Dgt.Pod.SSO.CreateCalendar.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نام تقویم
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string CalendarName { get; set; }

        /// <summary>
        /// توضیحات
        /// </summary>
        public string Description { get; set; }

        /// <summary>
        /// عرض جغرافیایی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Latitude { get; set; }

        /// <summary>
        /// طول جغرافیایی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Longitude { get; set; }

        /// <summary>
        /// منطقه زمانی
        /// </summary>
        public string TimeZone { get; set; }

        /// <summary>
        /// سطح دسترسی کاربر
        /// </summary>
        public string AccessLevel { get; set; }

        /// <summary>
        /// کد رنگ تقویم
        /// </summary>
        public string Color { get; set; }

        /// <summary>
        /// شناسه برچسب ها
        /// </summary>
        public List<long> Tags { get; set; }
    }
}