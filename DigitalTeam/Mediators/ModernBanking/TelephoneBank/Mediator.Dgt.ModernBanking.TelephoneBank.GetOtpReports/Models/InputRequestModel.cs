using Newtonsoft.Json;
using ServiceBus.ApiGateway.Core.Business.Helper;

namespace Mediator.Dgt.ModernBanking.TelephoneBank.GetOtpReports.Models
{
    internal class InputRequest
    {
        /// <summary>
        /// شماره تماس
        /// </summary>
        public string DestinationPhoneNumber { get; set; }

        /// <summary>
        /// شماره پیگیری
        /// </summary>
        public string ReferenceNumber { get; set; }

        /// <summary>
        /// وضعیت درخواست
        /// </summary>
        public string Status { get; set; }

        /// <summary>
        /// نوع پخش صدا
        /// </summary>
        public int? OtpType { get; set; }

        /// <summary>
        /// زمان شروع ارسال گزارش
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string FromDate { get; set; }

        /// <summary>
        /// زمان پایان ارسال گزارش
        /// </summary>
        [JsonConverter(typeof(ESBJsonConverter), "PDateTime(yyyy/MM/dd)=>1194")]
        public string ToDate { get; set; }

        /// <summary>
        /// تعداد ایتم های قابل نمایش در
        /// </summary>
        public int? Limit { get; set; }

        /// <summary>
        /// شماره صفحه گزار ش
        /// </summary>
        public int? Offset { get; set; }
    }
}
