using Newtonsoft.Json;

namespace Mediator.Dgt.PodNotinou.GetProfiles.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شناسه اصلی کاربر
        /// </summary>
        public string PrimaryId { get; set; }

        /// <summary>
        /// نوع شناسه اصلی
        /// </summary>
        public string PrimaryIdType { get; set; }

        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public bool Owner { get; set; }

        /// <summary>
        /// شناسه ثانویه پروفایل کاربر
        /// </summary>
        public string SecondaryId { get; set; }

        /// <summary>
        /// نوع شناسه ثانویه کاربر
        /// </summary>
        public string SecondaryIdType { get; set; }

        /// <summary>
        /// تعداد آیتم های بازگشتی
        /// </summary>
        public int? Size { get; set; }

        /// <summary>
        /// اندیس شروع اولین آیتم بازگشتی
        /// </summary>
        public int? Offset { get; set; }

        /// <summary>
        /// اطلاعات ارتباطی
        /// </summary>
        public bool? ContactInfo { get; set; }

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