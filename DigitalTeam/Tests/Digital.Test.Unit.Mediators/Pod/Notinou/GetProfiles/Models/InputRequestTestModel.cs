
namespace Digital.Test.Unit.Mediators.Pod.Notinou.GetProfiles.Models
{
    public class InputRequestTest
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
        public bool? Owner { get; set; }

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
    }
}