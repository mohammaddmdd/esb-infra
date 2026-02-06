using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetails.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه اصلی کاربر
        /// </summary>
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع شناسه اصلی کاربر
        /// </summary>
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// شناسه ثانویه کاربر
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه کاربر
        /// </summary>
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// شماره اولین آیتم
        /// </summary>
        public int? Offset { get; set; }

        /// <summary>
        /// اندازه لیست خروجی
        /// </summary>
        public int? Size { get; set; }

        /// <summary>
        /// نام رویداد
        /// </summary>
        public string EventName { get; set; }

        /// <summary>
        /// نام دسته بندی رویداد
        /// </summary>
        public string EventCategoryName { get; set; }

        /// <summary>
        /// وضعیت فعال بودن
        /// </summary>
        public bool? BusinessActivation { get; set; }

        /// <summary>
        /// همراه اطلاعات ارتباطی
        /// </summary>
        public bool? WithContactInfo { get; set; }

        /// <summary>
        /// وضعیت دسته بندی رویداد
        /// </summary>
        public bool? CategoryActivation { get; set; }

        /// <summary>
        /// شناسه کاربری
        /// </summary>
        public long? UserId { get; set; }

        /// <summary>
        /// نام کاربری
        /// </summary>
        public string Username { get; set; }
    }
}
