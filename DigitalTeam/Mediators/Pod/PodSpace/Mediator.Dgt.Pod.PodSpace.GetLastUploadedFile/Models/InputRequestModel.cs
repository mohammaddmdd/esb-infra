using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.PodSpace.GetLastUploadedFile.Models
{
    public class InputRequest
    {
        /// <summary>
        /// توکن احراز هویت
        /// </summary>
        public string Token { get; set; }

        /// <summary>
        ///  هش فایل 
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "NonEmptyString=>3064")]
        public string Hash { get; set; }

        /// <summary>
        ///   ایندکس شروع 
        /// </summary>
        public int? Start { get; set; }

        /// <summary>
        ///  تعداد آیتم بازگشتی. مقدار پیشفرض = 25  
        /// </summary>
        public int? Size { get; set; }

        /// <summary>
        ///  ترتيب نمايش لیست.مقدار پیشفرض = NAME
        /// </summary>
        public string Order { get; set; }

        /// <summary>
        ///  ترتیب صعودی/نزولی. مقدار پیشفرض = FALSE
        /// </summary>
        public bool? IsDesc { get; set; }

        /// <summary>
        /// نمایش راهنمای ناوبری. مقدار پیشفرض = FALSE
        /// </summary>
        public bool? Breadcrumb { get; set; }

        /// <summary>
        ///  هش اشتراک‌گذاری پوشه
        /// </summary>
        public string ShareHash { get; set; }

        /// <summary>
        /// کلمه عبور پوشه
        /// </summary>
        public string Password { get; set; }

        /// <summary>
        ///  فیلتر کردن خروجی بر اساس ویژگی مورد نظر
        /// </summary>
        public List<string> FilterAttribute { get; set; }

        /// <summary>
        ///  مقدار مورد نظر برای فیلتر داده شده	
        /// </summary>
        public string FilterValue { get; set; }

        /// <summary>
        /// مرتب سازی متوالی
        /// </summary>
        public string SequentialOrder { get; set; }

    }
}