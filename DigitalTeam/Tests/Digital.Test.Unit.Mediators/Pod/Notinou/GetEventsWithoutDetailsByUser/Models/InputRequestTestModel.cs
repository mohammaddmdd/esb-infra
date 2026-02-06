namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetEventsWithoutDetailsByUser.Models
{
    public class InputRequestTest
    {
        /// <summary>
        /// صاحب کسب و کار
        /// </summary>
        public bool? Owner { get; set; }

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
    }
}