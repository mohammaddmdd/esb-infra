using Newtonsoft.Json;

namespace Mediator.Dgt.Pod.Medad.GetAllDocuments.Models
{
    public class InputRequest
    {
        /// <summary>
        /// نوع سند_ فیلتر
        /// </summary>
        public string DocumentType { get; set; }

        /// <summary>
        /// دسته‌بندی- فیلتر
        /// </summary>
        public string Category { get; set; }

        /// <summary>
        /// شامل کردن اطلاعات دسته‌بندی والد
        /// </summary>
        public bool? AggregateCategory { get; set; }

        /// <summary>
        /// تعداد آیتم‌ها در هر صفحه
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        public long Size { get; set; }

        /// <summary>
        /// شماره صفحه
        /// </summary>
        public long? Offset { get; set; }

        /// <summary>
        /// جستجو در عنوان و توضیحات
        /// </summary>
        public string Search { get; set; }

        /// <summary>
        /// فیلد مرتب‌سازی
        /// </summary>
        public string SortBy { get; set; }

        /// <summary>
        /// جهت مرتب‌سازی
        /// </summary>
        public string SortOrder { get; set; }

    }
}
