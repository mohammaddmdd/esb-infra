using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.Pod.CorePlatform.CreditBlockedList.Models
{
    public class InputRequest
    {
        /// <summary>
        /// تعداد اندازه لیست خروجی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(1::)=>1194")]
        public long Size { get; set; }

        /// <summary>
        /// فاصله از مبدا لیست خروجی
        /// </summary>
        [JsonProperty(Required = Required.Always)]
        [JsonConverter(typeof(ESBJsonConverter), "Range(0::)=>1194")]
        public long Offset { get; set; }

        /// <summary>
        /// شناسه مسدودی
        /// </summary>
        public long? Id { get; set; }

        /// <summary>
        /// شماره موبایل
        /// </summary>
        public string CellPhoneNumber { get; set; }

        /// <summary>
        /// کد ملی
        /// </summary>
        public string NationalCode { get; set; }

        /// <summary>
        /// شناسه کاربر
        /// </summary>
        public string UserId { get; set; }

        /// <summary>
        /// نام کاربری
        /// </summary>
        public string Username { get; set; }

        /// <summary>
        /// حد پائین تاریخ ایجاد مسدودی
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string CreateDateFrom { get; set; }

        /// <summary>
        /// حد بالای تاریخ ایجاد مسدودی
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string CreateDateTo { get; set; }

        /// <summary>
        /// حد پائین تاریخ رفع مسدودی
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string UnBlockDateFrom { get; set; }

        /// <summary>
        /// حد بالای تاریخ رفع مسدودی
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string UnBlockDateTo { get; set; }

        /// <summary>
        /// کد مسدودی
        /// </summary>
        public string Hash {  get; set; }

        /// <summary>
        /// وضعیت مسدودی
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// نوع درگاه
        /// </summary>
        public string PaymentTerminalType { get; set; }
    }
}
