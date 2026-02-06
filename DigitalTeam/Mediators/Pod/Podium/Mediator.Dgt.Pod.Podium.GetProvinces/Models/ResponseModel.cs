using Newtonsoft.Json;
using System.Collections.Generic;

namespace Mediator.Dgt.Pod.Podium.GetProvinces.Models
{
    public class Response
    {
        /// <summary>
        /// نتیجه موفق یا ناموفق بودن سرویس
        /// در حالت موفق False و در حالت ناموفق True بر می گرداند
        /// </summary>
        [JsonProperty("hasError")]
        public bool? HasError { get; set; }

        /// <summary>شناسه خطا</summary>
        [JsonProperty("messageId")]
        public long? MessageId { get; set; }

        /// <summary>
        /// متن خطای ناموفق
        /// در صورتیکه پاسخ سرویس ناموفق باشد نمایش داده می شود
        /// </summary>
        [JsonProperty("message")]
        public string Message { get; set; }

        /// <summary>کد پیگیری</summary>
        [JsonProperty("referenceNumber")]
        public string ReferenceNumber { get; set; }

        /// <summary>کد خطا</summary>
        [JsonProperty("errorCode")]
        public string ErrorCode { get; set; }

        /// <summary>تعداد نتیجه</summary>
        [JsonProperty("count")]
        public int? Count { get; set; }

        /// <summary>مقدار توکن در هر لحظه</summary>
        [JsonProperty("ott")]
        public string Ott { get; set; }

        /// <summary>لیست استان‌ها</summary>
        [JsonProperty("result")]
        public List<ResponseResult> Result { get; set; }

    }
}
