using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Mediator;

namespace Mediator.Dgt.PodNotinou.GetEventsWithoutDetailsByUser.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه اصلی پروفایل
        /// </summary>
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع شناسه اصلی پروفایل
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
        /// شامل اطلاعات ارتباطی کاربر باشد
        /// </summary>
        public bool? WithContactInfo { get; set; }

        /// <summary>
        /// نام کاربری
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// شناسه کاربری
        /// </summary>
        public long? UserId { get; set; }

        public bool IsInvalidSize(int maxSize) => Size.ToSafeInt() > maxSize;
    }
}